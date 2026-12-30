# Rotation Geometry

The **Rotation Geometry** window represents the rotational state of a crystal as a 3×3 matrix and converts between Euler angles defined for different sets of rotation axes.

![Rotation Geometry](../assets/cap-en-auto/FormRotationMatrix.png)

ReciPro uses three Euler angles — **Ψ**, **Θ**, and **Φ** — applied in **Z–X–Z** order, but the axes of your goniometer may differ. Choose the rotation axes to match the goniometer, and this window gives the goniometer angles that correspond to the crystal orientation in ReciPro.

---

## Keyboard & mouse shortcuts

The ReciPro and experimental coordinate systems each have three 3-D views (goniometer, axes and objects). They use ReciPro's standard [OpenGL view navigation](21-shortcuts.md).

| Shortcut | Action |
|----------|--------|
| <kbd>F1</kbd> | Open this page of the online manual |
| Left-drag a view | Rotate the viewpoint (all six views rotate together; the crystal orientation does not change) |
| Mouse wheel, or Right-drag up/down | Zoom (the large goniometer views) |
| <kbd>CTRL</kbd> + Right-drag up/down | Change the camera distance (perspective mode only) |
| <kbd>CTRL</kbd> + Right double-click | Toggle orthographic / perspective projection |

The small *Axes* and *Objects* views have zoom and pan disabled.

---

## ReciPro coordinate system (ZXZ)

The left half of the window ("ReciPro coordinate system") shows the Euler angles of the current orientation (the same as in the Main window) and the rotation matrix. Both are **read-only**. To change the orientation, rotate the crystal in the Main window, use **Paste from Excel**, or (with **Link** on) edit the experimental-axis angles on the right; every change is propagated to the Main window and all linked simulators.

### Φ, Θ, Ψ (Z–X–Z Euler angles)

The crystal orientation is parametrised by three rotations. Described in the **body-fixed (intrinsic)** frame, they are applied in this order:

1. **Φ** — first rotation about the **Z** axis.
2. **Θ** — rotation about the **X** axis of the once-rotated frame.
3. **Ψ** — second rotation about the **Z** axis of the twice-rotated frame.

The same rotation seen in the **fixed laboratory** frame is the reverse sequence — Ψ about $Z$, then Θ about $X$, then Φ about $Z$ — which is the description used in [Appendix A1.1](appendix/a1-coordinate-system/1-orientation.md). Both give the identical matrix $R$ below.

### Rotation matrix

The 3 × 3 matrix produced from the current (Φ, Θ, Ψ).

The matrix follows one fixed convention everywhere it appears in ReciPro:

$$
\mathbf{v}_{\mathrm{rot}} = R\,\mathbf{v}_{0}
$$

- \(R\) is the **active** rotation of the crystal, expressed in the monitor-fixed laboratory frame (\(X\) right, \(Y\) up, \(Z\) toward the viewer — see [Appendix A1.1](appendix/a1-coordinate-system/1-orientation.md)).
- \(\mathbf{v}_{0}\) : Cartesian coordinates (a column vector) of a crystal-fixed direction in the **initial orientation** (\(c \parallel Z\), \(b\) in the \(YZ\) plane).
- \(\mathbf{v}_{\mathrm{rot}}\) : coordinates of the same direction after the rotation, still in the laboratory frame.
- At \(\Phi=\Theta=\Psi=0\), \(R\) is the identity. \(R\) is orthonormal with determinant +1, so the inverse transform is simply the transpose: \(R^{-1}=R^{\mathsf T}\).

In terms of the Euler angles, \(R = R_Z(\Phi)\,R_X(\Theta)\,R_Z(\Psi)\) (right-handed rotations about the fixed axes; \(\Psi\) acts on the vector first):

$$
R=\begin{pmatrix}
\cos\Phi\cos\Psi-\cos\Theta\,\sin\Phi\sin\Psi & -\cos\Phi\sin\Psi-\cos\Theta\,\sin\Phi\cos\Psi & \sin\Theta\,\sin\Phi\\
\sin\Phi\cos\Psi+\cos\Theta\,\cos\Phi\sin\Psi & -\sin\Phi\sin\Psi+\cos\Theta\,\cos\Phi\cos\Psi & -\sin\Theta\,\cos\Phi\\
\sin\Theta\,\sin\Psi & \sin\Theta\,\cos\Psi & \cos\Theta
\end{pmatrix}
$$

To apply it to crystallographic indices, first convert them to Cartesian coordinates in the initial orientation: a direction \([uvw]\) becomes \(\mathbf{v}_0 = u\mathbf{a}+v\mathbf{b}+w\mathbf{c}\), and a plane normal \((hkl)\) becomes \(\mathbf{v}_0 = h\mathbf{a}^{*}+k\mathbf{b}^{*}+l\mathbf{c}^{*}\) (reciprocal axes).

The same matrix, with \(R_{ij}\) = row \(i\), column \(j\), appears as:

- **Copy to Excel** / **Paste from Excel** in this window (3 × 3, tab-separated, rows from top to bottom);
- `Dir.GetRotationMatrix()` / `Dir.SetRotationMatrix()` in the [macro API](20-macro/1-built-in-functions.md) (nine elements in row order \(R_{11}, R_{12}, R_{13}, R_{21}, \ldots, R_{33}\)) and `Dir.GetEuler()` (returns the three angles \([\phi, \theta, \psi]\) in radians);
- the columns **R11**–**R33** of the candidate list saved by [Spot ID v2](11-spot-id-v2.md).

### OpenGL windows

Three coloured tori show the direction and rotation angle of each goniometer axis:

| Colour | Euler angle | Goniometer level |
|--------|------------|-----------------|
| **Yellow** | Φ | 1st (outermost) axis |
| **Light blue** | Θ | 2nd (middle) axis |
| **Pink** | Ψ | 3rd (innermost) axis |

The **red**, **green**, and **blue** arrows represent the X, Y, Z axes in real-space Cartesian coordinates, *not* the crystal axes shown in the Main window.

The grey sphere at the centre represents the sample. The small red / green / blue spheres (labelled **+a/−a**, **+b/−b**, **+c/−c**) mark the directions of the crystal's normalised *a*, *b*, *c* axes after the rotation (larger sphere = + end). At Φ = Θ = Ψ = 0 they show the initial crystal orientation (*c* ∥ +Z, *b* in the YZ plane), so *a* and *b* coincide with +X and +Y only for orthogonal cells.

### Buttons

| Button | Action |
|--------|--------|
| Copy to Excel | Copy the 3×3 rotation matrix as tab-separated text, one row per line |
| Paste from Excel | Set the rotation matrix from the clipboard (3×3, tab-separated). Small deviations such as spreadsheet rounding (up to 10⁻³) are corrected to the nearest rotation matrix; other values that are not a rotation matrix (orthonormal rows and columns, determinant +1) are rejected with a message |
| View along beam | Match the Main window projection (Z-axis perpendicular to screen) |
| View isometric | Switch to isometric projection |

---

## Experimental coordinate system

In the right half, choose the rotation axes of the goniometer, and read or set the angle of each axis.

### 1st, 2nd, 3rd axes

Select the rotation axis of each goniometer level (1st = outermost, 2nd = middle, 3rd = innermost) from **X**, **Y** or **Z** (positive directions of the laboratory frame only). The 2nd axis cannot be the same as the 1st, nor the 3rd the same as the 2nd. The default is **X – Z – Y**.

The angle of each axis is shown in the corresponding coloured box (yellow, light blue, pink) and can be entered directly (degrees; values outside −180…180° are wrapped). As in the ReciPro coordinate system, the rotations are composed with the 1st axis outermost:

$$
R_{\mathrm{exp}} = R_{\mathbf{e}_1}(\omega_1)\,R_{\mathbf{e}_2}(\omega_2)\,R_{\mathbf{e}_3}(\omega_3)
$$

(right-handed rotations about the fixed laboratory axes $\mathbf{e}_i$).

| Control | Action |
|---------|--------|
| **2nd axis** / **3rd axis** | Enable or disable that level (a goniometer with only one or two axes). Disabling sets its angle to 0. Disabling the 2nd axis also disables the 3rd. |
| **Fix** | Keep that angle at its current value while Link decomposes a new orientation into goniometer angles (see below). |
| **Reset angles** | Set all three experimental angles to 0. |

---

## Link

When **Link** is checked, the crystal orientation (ReciPro coordinate system) and the goniometer angles (Experimental coordinate system) are coupled. The offset $R_{\mathrm{base}} = R_{\mathrm{exp}}^{-1} R$ between the two systems at that moment is stored, and from then on $R = R_{\mathrm{exp}}\,R_{\mathrm{base}}$. While linked:

- editing an experimental angle rotates the crystal in every window;
- an incremental rotation (arrow buttons, CTRL+SHIFT+arrows, or dragging in the Main window or other windows) is converted into the enabled, non-**Fix**ed goniometer angles, and the crystal is set to the **nearest orientation the goniometer can reach** — so with fixed or disabled axes the crystal does not follow the mouse exactly;
- with a zone axis or plane normal **Fix**ed in the Main window, the incremental rotation is made about that direction before it is converted;
- setting an absolute orientation applies it exactly and **turns Link off** (the status bar of the Main window says so). These operations are: typing into the Main window's **Euler angles** boxes, **Reset rotation**, **View along** ▸ **Axis** / **Plane**, **Paste from Excel** in this window, selecting a crystal with a different orientation, applying an indexing result from another window, and setting the orientation from a macro. The goniometer angles, the **Fix** settings and the enabled axes are kept. Tick **Link** again to link at the new orientation.

If the crystal is rotated while this window is closed with **Link** on, reopening the window also re-bases the link on the current orientation.

### Example workflow

1. In the laboratory, set a goniometer so that the *a*-axis of a crystal is aligned with the X-ray incidence direction and the *b*-axis is horizontal.
2. Enter the laboratory goniometer's angles in the Experimental coordinate system.
3. In the Main window, rotate the crystal so that the *a*-axis faces the screen normal and the *b*-axis faces horizontal.
4. Check **Link** — when you rotate the crystal in the Main window, the required goniometer angles are automatically displayed.

---

## See also

- [Main window](0-main-window.md)
- [Stereonet](6-stereonet.md)
- [Basic coordinate system & crystal orientation](appendix/a1-coordinate-system/1-orientation.md)
- [Keyboard & mouse shortcuts](21-shortcuts.md)
