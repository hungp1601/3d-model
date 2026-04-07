import * as THREE from "https://esm.sh/three@0.170.0";
import { GLTFLoader } from "https://esm.sh/three@0.170.0/examples/jsm/loaders/GLTFLoader.js";
import { GunPart } from "./GunPart.js";
import { GunPartManager } from "./GunPartManager.js";
import { OrbitCamera } from "./OrbitCamera.js";
import { TooltipController } from "./TooltipController.js";
import { UIController } from "./UIController.js";

// ---------------------------------------------------------------
// Renderer & Scene
// ---------------------------------------------------------------
const canvas = document.getElementById("viewer");
const renderer = new THREE.WebGLRenderer({ canvas, antialias: true });
renderer.setSize(window.innerWidth, window.innerHeight);
renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
renderer.toneMapping = THREE.ACESFilmicToneMapping;
renderer.toneMappingExposure = 1.8;
renderer.outputColorSpace = THREE.SRGBColorSpace;

const scene = new THREE.Scene();
scene.background = new THREE.Color(0x1a2240);

// ---------------------------------------------------------------
// Camera
// ---------------------------------------------------------------
const camera = new THREE.PerspectiveCamera(
  50,
  window.innerWidth / window.innerHeight,
  0.01,
  100,
);

// ---------------------------------------------------------------
// Lighting
// ---------------------------------------------------------------
const dirLight = new THREE.DirectionalLight(0xffffff, 3);
dirLight.position.set(2, 3, 2);
scene.add(dirLight);

const ambientLight = new THREE.AmbientLight(0x8899cc, 1.5);
scene.add(ambientLight);

const fillLight = new THREE.DirectionalLight(0xaabbee, 1.2);
fillLight.position.set(-2, 1, -1);
scene.add(fillLight);

const rimLight = new THREE.DirectionalLight(0x6688cc, 0.8);
rimLight.position.set(0, -1, -2);
scene.add(rimLight);

// ---------------------------------------------------------------
// Orbit Camera
// ---------------------------------------------------------------
const orbitCamera = new OrbitCamera(camera, new THREE.Vector3(0, 0, 0), canvas);

// ---------------------------------------------------------------
// Load GLB Model
// ---------------------------------------------------------------
const loader = new GLTFLoader();
const MODEL_PATH = "mrc_-_modular_rifle_caseless.glb";

loader.load(
  MODEL_PATH,
  (gltf) => {
    const model = gltf.scene;

    // 1. Compute model bounding box and normalize
    const bbox = new THREE.Box3().setFromObject(model);
    const center = bbox.getCenter(new THREE.Vector3());
    const size = bbox.getSize(new THREE.Vector3());
    const maxDim = Math.max(size.x, size.y, size.z);
    const scale = 2.0 / maxDim;

    // Wrap in a pivot so scale and offset compose correctly
    const pivot = new THREE.Group();
    pivot.add(model);
    pivot.scale.multiplyScalar(scale);
    // Shift model inside pivot so its center lands at pivot origin
    model.position.copy(center).multiplyScalar(-1);
    pivot.updateMatrixWorld(true);

    // 2. Collect all meshes with their world Z positions
    const meshEntries = [];
    model.traverse((child) => {
      if (child.isMesh) {
        const worldPos = new THREE.Vector3();
        child.getWorldPosition(worldPos);
        meshEntries.push({ mesh: child, z: worldPos.z });
      }
    });

    // 3. Sort by Z (barrel axis — front to back)
    meshEntries.sort((a, b) => b.z - a.z);

    // 4. Determine Z range and split into 4 groups
    const zMin = meshEntries[meshEntries.length - 1].z;
    const zMax = meshEntries[0].z;
    const zRange = zMax - zMin;

    // Split: FlashHider front 15%, Barrel next 25%, Receiver next 35%, Bolt back 25%
    const splits = [
      zMax - zRange * 0.15,
      zMax - zRange * 0.4,
      zMax - zRange * 0.75,
    ];

    const partDefs = [
      {
        name: "FlashHider",
        vn: "Loa che lửa",
        offset: new THREE.Vector3(0, 0, 0.6),
      },
      {
        name: "Barrel",
        vn: "Nòng súng",
        offset: new THREE.Vector3(0, 0, 0.35),
      },
      {
        name: "Receiver",
        vn: "Hộp khoá nòng",
        offset: new THREE.Vector3(0, -0.3, 0),
      },
      { name: "Bolt", vn: "Khoá nòng", offset: new THREE.Vector3(0, 0.3, 0) },
    ];

    // Create 4 groups
    const groups = partDefs.map(() => new THREE.Group());

    // Assign each mesh to a group based on Z position
    for (const entry of meshEntries) {
      let idx;
      if (entry.z >= splits[0]) idx = 0;
      else if (entry.z >= splits[1]) idx = 1;
      else if (entry.z >= splits[2]) idx = 2;
      else idx = 3;
      groups[idx].attach(entry.mesh);
    }

    for (const g of groups) model.add(g);
    scene.add(pivot);

    // 5. Create GunPart instances
    const gunParts = partDefs.map(
      (def, i) => new GunPart(groups[i], def.vn, def.offset),
    );

    // 6. Wire up controllers
    const manager = new GunPartManager(camera, gunParts, canvas);
    manager.enable();

    const tooltipEl = document.getElementById("tooltip");
    new TooltipController(tooltipEl, manager);
    new UIController(manager, orbitCamera);

    // Hide loading indicator
    tooltipEl.style.display = "none";
    tooltipEl.style.transform = "";

    // 7. Animation loop
    const clock = new THREE.Clock();
    function animate() {
      requestAnimationFrame(animate);
      const dt = clock.getDelta();
      manager.update(dt);
      orbitCamera.update();
      renderer.render(scene, camera);
    }
    animate();
  },
  (xhr) => {
    if (xhr.total) {
      const pct = Math.round((xhr.loaded / xhr.total) * 100);
      const tip = document.getElementById("tooltip");
      tip.textContent = `Đang tải model... ${pct}%`;
      tip.style.display = "block";
      tip.style.left = "50%";
      tip.style.top = "50%";
      tip.style.transform = "translate(-50%, -50%)";
    }
  },
  (err) => {
    console.error("Failed to load GLB model:", err);
    const tip = document.getElementById("tooltip");
    tip.textContent = "Lỗi tải model!";
    tip.style.display = "block";
    tip.style.left = "50%";
    tip.style.top = "50%";
    tip.style.transform = "translate(-50%, -50%)";
  },
);

// ---------------------------------------------------------------
// Resize handling
// ---------------------------------------------------------------
window.addEventListener("resize", () => {
  camera.aspect = window.innerWidth / window.innerHeight;
  camera.updateProjectionMatrix();
  renderer.setSize(window.innerWidth, window.innerHeight);
});

// Render while model loads
function renderWhileLoading() {
  orbitCamera.update();
  renderer.render(scene, camera);
  if (scene.children.length <= 5) {
    requestAnimationFrame(renderWhileLoading);
  }
}
renderWhileLoading();
