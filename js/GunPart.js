import * as THREE from "https://esm.sh/three@0.170.0";

/**
 * Represents a single gun part with explode/collapse animation.
 * Port of GunPart.cs.
 */
export class GunPart {
  /**
   * @param {THREE.Mesh} mesh
   * @param {string} partNameVN - Vietnamese display name
   * @param {THREE.Vector3} explodedOffset - offset in parent local space
   * @param {number} animationSpeed - lerp speed (default 4)
   */
  constructor(mesh, partNameVN, explodedOffset, animationSpeed = 4) {
    this.mesh = mesh;
    this.partNameVN = partNameVN;
    this.explodedOffset = explodedOffset.clone();
    this.animationSpeed = animationSpeed;

    this._originalPosition = mesh.position.clone();
    this._targetPosition = mesh.position.clone();
    this._isExploded = false;
    this._isAnimating = false;
  }

  get isExploded() {
    return this._isExploded;
  }

  /** Called each frame. Lerps mesh toward target position. */
  update(deltaTime) {
    if (!this._isAnimating) return;

    this.mesh.position.lerp(
      this._targetPosition,
      deltaTime * this.animationSpeed,
    );

    if (this.mesh.position.distanceTo(this._targetPosition) < 0.0005) {
      this.mesh.position.copy(this._targetPosition);
      this._isAnimating = false;
    }
  }

  /** Toggle between exploded and assembled states. */
  toggleExplode() {
    this._isExploded = !this._isExploded;
    this._targetPosition = this._isExploded
      ? this._originalPosition.clone().add(this.explodedOffset)
      : this._originalPosition.clone();
    this._isAnimating = true;
  }

  /** Force explode (if not already exploded). */
  explode() {
    if (this._isExploded) return;
    this._isExploded = true;
    this._targetPosition = this._originalPosition
      .clone()
      .add(this.explodedOffset);
    this._isAnimating = true;
  }

  /** Force reset to assembled position (if exploded). */
  resetPart() {
    if (!this._isExploded) return;
    this._isExploded = false;
    this._targetPosition = this._originalPosition.clone();
    this._isAnimating = true;
  }
}
