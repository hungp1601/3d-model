import * as THREE from "https://esm.sh/three@0.170.0";

/**
 * Manages all gun parts: raycasting for click/hover, explode/reset API.
 * Port of GunPartManager.cs.
 */
export class GunPartManager {
  /**
   * @param {THREE.PerspectiveCamera} camera
   * @param {import('./GunPart.js').GunPart[]} parts
   * @param {HTMLCanvasElement} canvas
   */
  constructor(camera, parts, canvas) {
    this.camera = camera;
    this.parts = parts;
    this.canvas = canvas;

    this._raycaster = new THREE.Raycaster();
    this._mouse = new THREE.Vector2();
    this._lastHovered = null;

    /** @type {((part: import('./GunPart.js').GunPart) => void)|null} */
    this.onPartHovered = null;
    /** @type {(() => void)|null} */
    this.onPartUnhovered = null;

    // Track drag distance to distinguish click from orbit drag
    this._pointerDownPos = { x: 0, y: 0 };
    this._dragThreshold = 4; // pixels
    this._isolatedPart = null; // currently isolated (solo) part

    this._onDownBound = (e) => this._onDown(e);
    this._onUpBound = (e) => this._onUp(e);
    this._onMoveBound = (e) => this._onMove(e);
  }

  /** Start listening for pointer events on the canvas. */
  enable() {
    this.canvas.addEventListener("pointerdown", this._onDownBound);
    this.canvas.addEventListener("pointerup", this._onUpBound);
    this.canvas.addEventListener("pointermove", this._onMoveBound);
  }

  /** Update mouse NDC coords from a DOM event. */
  _updateMouse(e) {
    const rect = this.canvas.getBoundingClientRect();
    this._mouse.x = ((e.clientX - rect.left) / rect.width) * 2 - 1;
    this._mouse.y = -((e.clientY - rect.top) / rect.height) * 2 + 1;
  }

  /** Raycast against all part meshes/groups. Returns GunPart or null. */
  _raycastPart() {
    this._raycaster.setFromCamera(this._mouse, this.camera);
    const objects = this.parts.map((p) => p.mesh);
    const hits = this._raycaster.intersectObjects(objects, true);
    if (hits.length === 0) return null;
    // Walk up from hit object to find which part group/mesh owns it
    let obj = hits[0].object;
    while (obj) {
      const part = this.parts.find((p) => p.mesh === obj);
      if (part) return part;
      obj = obj.parent;
    }
    return null;
  }

  _onDown(e) {
    if (e.button !== 0) return;
    this._pointerDownPos.x = e.clientX;
    this._pointerDownPos.y = e.clientY;
  }

  _onUp(e) {
    if (e.button !== 0) return;
    const dx = e.clientX - this._pointerDownPos.x;
    const dy = e.clientY - this._pointerDownPos.y;
    if (Math.sqrt(dx * dx + dy * dy) > this._dragThreshold) return; // was a drag, not a click

    this._updateMouse(e);
    const part = this._raycastPart();
    if (part) this._isolatePart(part);
  }

  /**
   * Isolate a clicked part: hide all others.
   * If the same part is clicked again, show all (toggle back).
   */
  _isolatePart(part) {
    if (this._isolatedPart === part) {
      // Un-isolate: show all parts
      for (const p of this.parts) p.mesh.visible = true;
      this._isolatedPart = null;
    } else {
      // Isolate: hide all except clicked part
      for (const p of this.parts) {
        p.mesh.visible = p === part;
      }
      this._isolatedPart = part;
    }
  }

  _onMove(e) {
    this._updateMouse(e);
    const hitPart = this._raycastPart();

    if (hitPart) {
      this.canvas.style.cursor = "pointer";
      if (hitPart !== this._lastHovered) {
        this._lastHovered = hitPart;
        if (this.onPartHovered) this.onPartHovered(hitPart);
      }
    } else {
      this.canvas.style.cursor = "default";
      if (this._lastHovered) {
        this._lastHovered = null;
        if (this.onPartUnhovered) this.onPartUnhovered();
      }
    }
  }

  /** Explode all parts. */
  explodeAll() {
    for (const part of this.parts) part.explode();
  }

  /** Reset (reassemble) all parts and show everything. */
  resetAll() {
    for (const part of this.parts) {
      part.resetPart();
      part.mesh.visible = true;
    }
    this._isolatedPart = null;
  }

  /** Toggle a specific part by index (isolate it). */
  togglePart(index) {
    if (index >= 0 && index < this.parts.length) {
      this._isolatePart(this.parts[index]);
    }
  }

  /** Update all part animations. Call each frame. */
  update(deltaTime) {
    for (const part of this.parts) part.update(deltaTime);
  }
}
