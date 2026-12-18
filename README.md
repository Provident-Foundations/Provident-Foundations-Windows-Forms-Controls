<link rel="stylesheet" href="provident-foundations.css">
<div style="text-align:center;">
	<img src="PFBanner.png" alt="Corporate Logo" width="500" height="128" style="display:block; margin:auto;">
	<span style="font-family: Cinzel; font-weight: 100; font-size: 16pt; margin-bottom:0.25px"> Provident Foundations Framework Version 0.91.1.0</span>
</div>

<hr style="border: none; height: 1px; background: linear-gradient(to right, #FFC28840, #FF001A46);">

<div style="text-align:justify">
This is a general purpose .NET Class Library for application development specifically for .NET 11.  There are no guarantees provided, so use at your own discretion.  Code from the original Provident Foundations Framework is re-used here with improvements and optimizations,
but instead of being split into multiple libraries, the code is now combined into a single library 
with specific namespaces for easier use and deployment.
</div>

### MetallicLabel

`Provident.Foundations.WinForms.Controls.MetallicLabel` is a decorative, centered single-line heading with a metallic gradient, outline, and shadow. Set `Text`, `Font`, and `Size`. The four gradient stops are `GradientStartColor`, `GradientMidColor` (also `ForeColor`), `GradientDarkColor`, and `GradientEndColor`; `GradientDirection` selects the direction. `ShadowEnabled` toggles the shadow, and `ShadowSize` controls its soft-edge radius in 96-DPI pixels (0 is sharp; values are clamped to 0–20). Use a transparent background to show the parent control behind it, leave `AutoSize` off, and allow room for the shadow. Text is supersampled except for very large controls, which use directly antialiased paths to limit memory use. The effect is simulated, not photographic. Path-based text does not replicate a standard label's layout, shaping, mnemonic handling, or `Paint` event; use a standard label for body text and complex scripts.

### <span style="margin-bottom:0.25px">The **Common** Namespace</span>

<hr style="border: none; height: 1px; background: linear-gradient(to right, #FFC28840, #001A46);">

#### Former Namespace:	`Provident.Foundations.Shared`
#### Current Namespace:	`Provident.Foundation`

<hr style="border: none; height: 1px; background: linear-gradient(to right, #FFC28840, #001A46);">

<div style="text-align:justify">
This namespace contains the core classes and methods that are used across the entire framework. It includes a variety of abstract base classes, utility functions, and common data structures that facilitate 
application development.  There are several sub-namespaces and folders that contain specific types of classes, some of which (but not all) are listed below for the `Provident.Foundation` namespace.
</div>

<hr style="border: none; height: 1px; background: linear-gradient(to right, #FFC28840, #001A46);">

**Notable Classes and Interfaces In The `Provident.Foundations.Abstractions` namespace:**

<hr style="border: none; height: 1px; background: linear-gradient(to right, #FFC28840, #001A46);">

**Interfaces that define the contract for:**

<table style="width:100%; border-collapse: collapse; border: 1px solid black;">
	<tr>
		<td><code>IExceptionTracking</code></td>
		<td> Classes that require exception tracking during operation.</td>
	</tr>
	<tr>
		<td><code>IOperationResult</code></td>
		<td>Classes that represent the result of an operation, including success/failure status and any associated errors or messages.</td>
	</tr>
	<tr>
		<td><code>IOperationResult&lt;T&gt;</code></td>
		<td> Any <code>IOperationResult&lt;T&gt;</code> implementations that also contain or return data.</td>
	</tr>
</table>
<br/>

**Abstract Classes that provide the base implementation for:**

<table style="width:100%; border-collapse: collapse; border: 1px solid linear-gradient(to right, limegreen, blue);">
	<tr>
		<td><code>DisposableObjectBase</code></td>
		<td>the <code>IDisposable</code> pattern.</td>
	</tr>
	<tr>
		<td><code>PropertyAwareBase</code></td>
		<td>the <code>INotifyPropertyChanged</code> pattern.</td>
	</tr>
	<tr>
		<td><code>ExceptionTrackingBase</code></td>
		<td>Classes whose operations require catching and tracking of exceptions during operation.</td>
	</tr>
	<tr>
		<td><code>LoggableBase</code></td>
		<td> Classes whose operations require logging and dependency-injection of the <code>ILogger</code> interface.</td>
	</tr>
	<tr>
		<td><code>StaticLoggableBase</code></td>
		<td>Classes whose operations require logging, but utilize a static instance for writing to a single log file.</td>
	</tr>
	<tr>
		<td><code>BusinessBase</code></td>
		<td> General purpose business objects.</td>
	</tr>
	<tr>
		<td><code>BusinessBase&lt;T&gt;</code></td>
		<td>General purpose business objects with a specific data type.</td>
	</tr>
</table>
<br/>
