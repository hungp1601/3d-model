/**
 * Shows a tooltip near the cursor when hovering over a gun part.
 * Port of TooltipController.cs.
 */
export class TooltipController {
  /**
   * @param {HTMLElement} tooltipEl - the tooltip DOM element
   * @param {import('./GunPartManager.js').GunPartManager} manager
   */
  constructor(tooltipEl, manager) {
    this.el = tooltipEl;
    this.offsetX = 18;
    this.offsetY = -18;
    this._mouseX = 0;
    this._mouseY = 0;
    this._visible = false;

    // Subscribe to hover events
    manager.onPartHovered = (part) => this._show(part.partNameVN);
    manager.onPartUnhovered = () => this._hide();

    // Track mouse position globally
    window.addEventListener('pointermove', (e) => {
      this._mouseX = e.clientX;
      this._mouseY = e.clientY;
      if (this._visible) this._updatePosition();
    });
  }

  _show(text) {
    this.el.textContent = text;
    this.el.style.display = 'block';
    this._visible = true;
    this._updatePosition();
  }

  _hide() {
    this.el.style.display = 'none';
    this._visible = false;
  }

  _updatePosition() {
    const vw = window.innerWidth;
    const vh = window.innerHeight;
    const rect = this.el.getBoundingClientRect();
    const w = rect.width;
    const h = rect.height;

    let x = this._mouseX + this.offsetX;
    let y = this._mouseY + this.offsetY;

    // Clamp to viewport edges
    if (x + w > vw) x = vw - w - 4;
    if (x < 0) x = 4;
    if (y + h > vh) y = vh - h - 4;
    if (y < 0) y = 4;

    this.el.style.left = x + 'px';
    this.el.style.top = y + 'px';
  }
}
