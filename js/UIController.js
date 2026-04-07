/**
 * Wires sidebar buttons to GunPartManager and OrbitCamera.
 * Port of UIController.cs.
 */
export class UIController {
  /**
   * @param {import('./GunPartManager.js').GunPartManager} manager
   * @param {import('./OrbitCamera.js').OrbitCamera} orbitCamera
   */
  constructor(manager, orbitCamera) {
    this.manager = manager;
    this.orbitCamera = orbitCamera;

    // "Back" button — reset camera + reassemble all
    const backBtn = document.getElementById("btn-back");
    if (backBtn) {
      backBtn.addEventListener("pointerdown", (e) => e.stopPropagation());
      backBtn.addEventListener("click", (e) => {
        e.stopPropagation();
        manager.resetAll();
        orbitCamera.resetAll();
      });
    }

    // Sidebar buttons
    const sidebarBtns = document.querySelectorAll(".sidebar-btn");
    sidebarBtns.forEach((btn) => {
      // Prevent orbit camera from reacting to clicks on buttons
      btn.addEventListener("pointerdown", (e) => e.stopPropagation());

      btn.addEventListener("click", (e) => {
        e.stopPropagation();
        const action = btn.dataset.action;
        const partIdx = btn.dataset.part;

        if (action === "reset") {
          manager.resetAll();
        } else if (partIdx !== undefined) {
          manager.togglePart(parseInt(partIdx, 10));
        }
      });
    });
  }
}
