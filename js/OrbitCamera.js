import * as THREE from "https://esm.sh/three@0.170.0";

/**
 * Orbit camera controller.
 * Left-drag → orbit, scroll → zoom, middle-drag → pan.
 * Port of OrbitCamera.cs.
 */
export class OrbitCamera {
  /**
   * @param {THREE.PerspectiveCamera} camera
   * @param {THREE.Vector3} targetPos - world position to orbit around
   * @param {HTMLCanvasElement} canvas
   */
  constructor(camera, targetPos, canvas) {
    this.camera = camera;
    this.targetPos = targetPos.clone();
    this.canvas = canvas;

    // Orbit settings
    this.orbitSpeed = 50;
    this.minVerticalAngle = -80;
    this.maxVerticalAngle = 80;

    // Zoom settings
    this.zoomSpeed = 0.6;
    this.minDistance = 0.3;
    this.maxDistance = 10;

    // Pan settings
    this.panSpeed = 0.06;

    // State — side view of the gun
    this._yaw = 90;
    this._pitch = 10;
    this._distance = 3;
    this._pivotOffset = new THREE.Vector3();

    // Initial state (for resetAll)
    this._initYaw = 90;
    this._initPitch = 10;
    this._initDistance = 3;

    // Mouse tracking
    this._isDragging = false;
    this._isPanning = false;
    this._prevMouse = { x: 0, y: 0 };

    this._bindEvents();
    this.update();
  }

  _bindEvents() {
    const c = this.canvas;

    c.addEventListener("pointerdown", (e) => {
      if (e.button === 0) {
        // Left
        this._isDragging = true;
      } else if (e.button === 1) {
        // Middle
        this._isPanning = true;
      }
      this._prevMouse.x = e.clientX;
      this._prevMouse.y = e.clientY;
    });

    window.addEventListener("pointermove", (e) => {
      const dx = e.clientX - this._prevMouse.x;
      const dy = e.clientY - this._prevMouse.y;
      this._prevMouse.x = e.clientX;
      this._prevMouse.y = e.clientY;

      if (this._isDragging) {
        this._yaw += dx * this.orbitSpeed * 0.002;
        this._pitch -= dy * this.orbitSpeed * 0.002;
        this._pitch = THREE.MathUtils.clamp(
          this._pitch,
          this.minVerticalAngle,
          this.maxVerticalAngle,
        );
      }

      if (this._isPanning) {
        const panX = -dx * this.panSpeed * 0.003;
        const panY = -dy * this.panSpeed * 0.003;
        // pan in camera-local right/up directions
        const right = new THREE.Vector3();
        const up = new THREE.Vector3();
        this.camera.getWorldDirection(new THREE.Vector3());
        right.setFromMatrixColumn(this.camera.matrixWorld, 0);
        up.setFromMatrixColumn(this.camera.matrixWorld, 1);
        this._pivotOffset.addScaledVector(right, panX);
        this._pivotOffset.addScaledVector(up, panY);
      }
    });

    window.addEventListener("pointerup", (e) => {
      if (e.button === 0) this._isDragging = false;
      if (e.button === 1) this._isPanning = false;
    });

    c.addEventListener(
      "wheel",
      (e) => {
        e.preventDefault();
        // deltaY > 0 = scroll down = zoom out (increase distance)
        this._distance += e.deltaY * this.zoomSpeed * 0.002;
        this._distance = THREE.MathUtils.clamp(
          this._distance,
          this.minDistance,
          this.maxDistance,
        );
      },
      { passive: false },
    );

    c.addEventListener("contextmenu", (e) => e.preventDefault());
  }

  /** Apply camera transform — call each frame. */
  update() {
    const pitchRad = THREE.MathUtils.degToRad(this._pitch);
    const yawRad = THREE.MathUtils.degToRad(this._yaw);

    const rotation = new THREE.Quaternion().setFromEuler(
      new THREE.Euler(pitchRad, yawRad, 0, "YXZ"),
    );
    const forward = new THREE.Vector3(0, 0, 1).applyQuaternion(rotation);

    const pivotPos = this.targetPos.clone().add(this._pivotOffset);
    this.camera.position
      .copy(pivotPos)
      .addScaledVector(forward, this._distance);
    this.camera.lookAt(pivotPos);
  }

  /** Reset pan offset to center. */
  resetPan() {
    this._pivotOffset.set(0, 0, 0);
  }

  /** Reset everything to initial state. */
  resetAll() {
    this._yaw = this._initYaw;
    this._pitch = this._initPitch;
    this._distance = this._initDistance;
    this._pivotOffset.set(0, 0, 0);
  }

  /** True if user is currently dragging (orbit or pan). */
  get isDragging() {
    return this._isDragging || this._isPanning;
  }
}
