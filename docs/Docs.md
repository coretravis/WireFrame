# WireFrameUI
## Complete Documentation & Component Reference

> A Straight-forward .NET Blazor component library.

**Version:** 1.0  
**Package:** WireFrame.UI  
**Framework:** .NET 9 +  

---

## Table of Contents

1. [Overview](#overview)
2. [Installation](#installation)
3. [Core Concepts](#core-concepts)
4. [Layout Components](#layout-components)
5. [Button Components](#button-components)
6. [Form Components](#form-components)
7. [Display Components](#display-components)
8. [Data Visualization](#data-visualization)
9. [Navigation Components](#navigation-components)
10. [Picker Components](#picker-components)]
12. [Overlay Components](#overlay-components)
13. [Progress & Loading](#progress--loading)
14. [Media Components](#media-components)
15. [Utility Components](#utility-components)
16. [Utility Classes](#utility-classes)
17. [Icons](#icons)]
18. [Best Practices](#best-practices)
19. [Theming & Customization](#theming--customization)

---

## Overview

### What is WireFrameUI?

WireFrameUI is a Blazor component library providing over 50 components following a flat, minimalist design philosophy inspired by technical engineering diagrams.

### Key Features

**Zero JavaScript** - Pure CSS-driven components
**Strongly Typed** - Enum support for all variants, sizes, and states  
**Two-way Binding** - Complete `@bind` support across all form components  
**Event Callbacks** - Rich event handling with EventCallback pattern  
**Mobile-First** - Touch-friendly (44px minimum tap targets) and fully responsive  
**Customizable** - Extensive parameter support and pass-through attributes  
**No Dependencies** - Pure C# and CSS implementation  
**Over 50 Components** - Comprehensive component library  

### Design System

**Color Palette:**
```css
/* Backgrounds */
--color-bg-primary: #1a1a1a
--color-bg-secondary: #242424
--color-bg-tertiary: #2a2a2a

/* Text */
--color-text-primary: #e0e0e0
--color-text-secondary: #a0a0a0
--color-text-tertiary: #808080

/* Borders */
--color-border-primary: #404040
--color-border-secondary: #505050

/* Accents */
--color-accent-blue: #4a9eff
--color-accent-green: #4ade80
--color-accent-orange: #fb923c
--color-accent-red: #f87171
--color-accent-purple: #a78bfa
--color-accent-yellow: #fbbf24
```

**Design Principles:**
- **Flat Design**: No shadows, gradients, or 3D effects
- **2px Stroke Standard**: Clean borders and outlines
- **Monochromatic Dark Theme**: Dark backgrounds with selective color accents
- **Technical Aesthetic**: Engineering diagram-inspired visual style
- **Minimal Animation**: Fast 100ms transitions only

---

## Installation

### Step 1: Install NuGet Package

```bash
# Using .NET CLI
dotnet add package WireFrame.UI

# Using Package Manager Console
Install-Package WireFrame.UI
```

### Step 2: Add CSS References

Add to your `wwwroot/index.html`:

```html
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    
    <!-- Wireframe UI Bundled CSS (Recommended) -->
    <link href="_content/WireFrame.UI/css/wireframe/bundle.css" rel="stylesheet" />
    
    <!-- OR use minified version for production -->
    <link href="_content/WireFrame.UI/css/wireframe/bundle.min.css" rel="stylesheet" />
    
    <!-- OR include individual files as needed -->
    <link href="_content/WireFrame.UI/css/wireframe/base.css" rel="stylesheet" />
    <link href="_content/WireFrame.UI/css/wireframe/buttons.css" rel="stylesheet" />
    <link href="_content/WireFrame.UI/css/wireframe/buttons.mobile.css" rel="stylesheet" />
    <!-- Add other component CSS as needed -->
</head>
<body>
    <div id="app"></div>
    <script src="_framework/blazor.webassembly.js"></script>
</body>
</html>
```

### Step 3: Update _Imports.razor

```razor
@using Microsoft.AspNetCore.Components
@using Microsoft.AspNetCore.Components.Web
@using WireFrame.UI
@using WireFrame.UI.Components
```

### Step 4: Quick Start Example

```razor
@page "/example"

<WfContainer>
    <WfRow Gap="WfRow.GapSize.Medium">
        <WfColumn Span="12">
            <WfCard Title="Welcome" Accent="true" AccentColorType="WfCard.AccentColor.Primary">
                <p>Get started with WireFrameUI components!</p>
                <WfButton Variant="WfButton.ButtonVariant.Primary" Filled="true">
                    Click Me
                </WfButton>
            </WfCard>
        </WfColumn>
    </WfRow>
</WfContainer>
```

---

## Core Concepts

### Two-Way Binding

Form components support Blazor's two-way binding:

```razor
<WfInput @bind-Value="email" />
<WfCheckbox @bind-Checked="agreed" />
<WfSelect @bind-Value="country" TValue="string" />
<WfTextarea @bind-Value="description" />
<WfSwitch @bind-Checked="enabled" />
<WfRadio @bind-SelectedValue="option" />
<WfRange @bind-Value="volume" />
```

### Event Callbacks

Components support standard event callbacks:

```razor
<WfButton OnClick="HandleClick">Click</WfButton>
<WfInput ValueChanged="OnInputChange" />
<WfModal IsVisibleChanged="OnModalToggle" />
<WfDropdown><!-- Dropdown uses internal toggle --></WfDropdown>
```

### Strongly Typed Enums

All components use enums for type safety:

```razor
<WfButton Variant="WfButton.ButtonVariant.Primary" 
          Size="WfButton.ButtonSize.Large" />

<WfAlert Variant="WfAlert.AlertVariant.Success" />

<WfProgress Variant="WfProgress.ProgressVariant.Warning" 
            Size="WfProgress.ProgressSize.Medium" />
```

### Additional Attributes

Pass custom HTML attributes to any component:

```razor
<WfButton id="submit-btn" data-test="submit" aria-label="Submit form">
    Submit
</WfButton>

<WfCard class="my-custom-class" style="margin-top: 2rem;">
    Content
</WfCard>
```

---

## Layout Components

### WfContainer

**Purpose**: Responsive container with optional fluid layout.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Content to render |
| `Fluid` | `bool` | false | Full-width container |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**
- `.container` - Fixed-width container (max-width: 1200px)
- `.container-fluid` - Full-width container

**Usage:**

```razor
<!-- Fixed-width container -->
<WfContainer>
    <p>Centered content with max-width</p>
</WfContainer>

<!-- Fluid container -->
<WfContainer Fluid="true">
    <p>Full-width content</p>
</WfContainer>
```

---

### WfRow

**Purpose**: Flexbox row container for grid layout.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Column components |
| `Gap` | `GapSize` | None | Spacing between columns |
| `NoGutters` | `bool` | false | Remove column gutters |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**GapSize Enum:**
- `None` - No gap
- `Small` - 0.5rem (8px)
- `Medium` - 1rem (16px)
- `Large` - 1.5rem (24px)
- `ExtraLarge` - 2rem (32px)

**Generated CSS Classes:**
- `.row` - Base row class
- `.row-gap-sm` - Small gap
- `.row-gap-md` - Medium gap
- `.row-gap-lg` - Large gap
- `.row-gap-xl` - Extra large gap
- `.row-no-gutters` - No gutters

**Usage:**

```razor
<WfRow Gap="WfRow.GapSize.Medium">
    <WfColumn Span="6">Column 1</WfColumn>
    <WfColumn Span="6">Column 2</WfColumn>
</WfRow>

<WfRow NoGutters="true">
    <WfColumn Span="4">No gutter</WfColumn>
    <WfColumn Span="4">No gutter</WfColumn>
    <WfColumn Span="4">No gutter</WfColumn>
</WfRow>
```

---

### WfColumn

**Purpose**: Responsive grid column using 12-column system.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Column content |
| `Span` | `int?` | null | Column span (1-12) |
| `Xs` | `int?` | null | Extra small (<576px) |
| `Sm` | `int?` | null | Small (≥576px) |
| `Md` | `int?` | null | Medium (≥768px) |
| `Lg` | `int?` | null | Large (≥992px) |
| `Xl` | `int?` | null | Extra large (≥1200px) |
| `MobileSpan` | `int?` | null | Mobile-specific span |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**
- `.col` - Auto-width column
- `.col-{n}` - Fixed span (1-12)
- `.col-xs-{n}` - Extra small breakpoint
- `.col-sm-{n}` - Small breakpoint
- `.col-md-{n}` - Medium breakpoint
- `.col-lg-{n}` - Large breakpoint
- `.col-xl-{n}` - Extra large breakpoint
- `.col-mobile-{n}` - Mobile span

**Usage:**

```razor
<!-- Equal columns -->
<WfRow>
    <WfColumn Span="4">One third</WfColumn>
    <WfColumn Span="4">One third</WfColumn>
    <WfColumn Span="4">One third</WfColumn>
</WfRow>

<!-- Responsive columns -->
<WfRow>
    <WfColumn Xs="12" Md="8">Main content</WfColumn>
    <WfColumn Xs="12" Md="4">Sidebar</WfColumn>
</WfRow>

<!-- Auto-width column -->
<WfRow>
    <WfColumn>Auto width</WfColumn>
</WfRow>
```

---

## Button Components

### WfButton

**Purpose**: Versatile button component with multiple variants and states.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Button content |
| `Icon` | `string?` | null | Icon character |
| `IconPosition` | `IconPlacement` | Left | Icon position |
| `Variant` | `ButtonVariant` | Default | Color variant |
| `Size` | `ButtonSize` | Medium | Button size |
| `Filled` | `bool` | false | Solid background |
| `Ghost` | `bool` | false | Ghost style |
| `Loading` | `bool` | false | Loading state |
| `Disabled` | `bool` | false | Disabled state |
| `FullWidthMobile` | `bool` | false | Full width on mobile |
| `IconOnly` | `bool` | false | Icon-only button |
| `Type` | `string` | "button" | HTML button type |
| `OnClick` | `EventCallback<MouseEventArgs>` | - | Click handler |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**ButtonVariant Enum:**
- `Default` - Default styling
- `Primary` - Blue accent
- `Success` - Green accent
- `Warning` - Orange accent
- `Error` - Red accent
- `Secondary` - Secondary styling
- `Ghost` - Transparent style

**ButtonSize Enum:**
- `Small` - Small button
- `Medium` - Default size
- `Large` - Large button
- `ExtraLarge` - Extra large button

**IconPlacement Enum:**
- `Left` - Icon on left side
- `Right` - Icon on right side

**Generated CSS Classes:**
- `.btn` - Base button
- `.btn-primary` - Primary variant
- `.btn-success` - Success variant
- `.btn-warning` - Warning variant
- `.btn-error` - Error variant
- `.btn-secondary` - Secondary variant
- `.btn-ghost` - Ghost variant
- `.btn-sm` - Small size
- `.btn-lg` - Large size
- `.btn-xl` - Extra large size
- `.btn-filled` - Filled style
- `.btn-icon` - Icon-only button
- `.loading` - Loading state
- `.btn-mobile-block` - Full width on mobile

**Usage:**

```razor
<!-- Basic buttons -->
<WfButton>Default</WfButton>
<WfButton Variant="WfButton.ButtonVariant.Primary">Primary</WfButton>
<WfButton Variant="WfButton.ButtonVariant.Success">Success</WfButton>

<!-- Filled button -->
<WfButton Variant="WfButton.ButtonVariant.Primary" Filled="true">
    Filled Primary
</WfButton>

<!-- Button sizes -->
<WfButton Size="WfButton.ButtonSize.Small">Small</WfButton>
<WfButton Size="WfButton.ButtonSize.Large">Large</WfButton>

<!-- With icon -->
<WfButton Icon="✓" Variant="WfButton.ButtonVariant.Success">
    Save
</WfButton>

<!-- Icon only -->
<WfButton IconOnly="true" Icon="×" />

<!-- Loading state -->
<WfButton Loading="true" Variant="WfButton.ButtonVariant.Primary">
    Processing...
</WfButton>

<!-- With click handler -->
<WfButton OnClick="HandleSubmit" Variant="WfButton.ButtonVariant.Primary">
    Submit
</WfButton>

@code {
    private void HandleSubmit()
    {
        // Handle click
    }
}
```

---

### WfButtonGroup

**Purpose**: Group related buttons together.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Button group content |
| `Vertical` | `bool` | false | Vertical layout |
| `Size` | `ButtonGroupSize` | Medium | Button group size |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**ButtonGroupSize Enum:**
- `Small` - Small button group
- `Medium` - Default size
- `Large` - Large button group

**Generated CSS Classes:**
- `.btn-group` - Horizontal button group
- `.btn-group-vertical` - Vertical button group
- `.btn-group-sm` - Small size
- `.btn-group-lg` - Large size

**Usage:**

```razor
<!-- Horizontal button group -->
<WfButtonGroup>
    <WfButton>Left</WfButton>
    <WfButton>Middle</WfButton>
    <WfButton>Right</WfButton>
</WfButtonGroup>

<!-- Vertical button group -->
<WfButtonGroup Vertical="true">
    <WfButton>Top</WfButton>
    <WfButton>Middle</WfButton>
    <WfButton>Bottom</WfButton>
</WfButtonGroup>
```

---

## Form Components

### WfInput

**Purpose**: Text input field with validation and labels.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Value` | `string?` | null | Input value (@bind-Value) |
| `ValueChanged` | `EventCallback<string>` | - | Value change event |
| `Label` | `string?` | null | Input label |
| `Placeholder` | `string?` | null | Placeholder text |
| `HelpText` | `string?` | null | Help text |
| `ErrorMessage` | `string?` | null | Error message |
| `Type` | `string` | "text" | HTML input type |
| `Required` | `bool` | false | Required indicator |
| `Disabled` | `bool` | false | Disable input |
| `ReadOnly` | `bool` | false | Read-only input |
| `Size` | `InputSize` | Medium | Input size |
| `State` | `ValidationState` | None | Validation state |
| `ContainerClass` | `string` | "" | Container CSS classes |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**InputSize Enum:**
- `Small` - Small input
- `Medium` - Default size
- `Large` - Large input

**ValidationState Enum:**
- `None` - No validation
- `Valid` - Valid state (green)
- `Invalid` - Invalid state (red)

**Generated CSS Classes:**
- `.form-group` - Form group container
- `.form-label` - Label
- `.form-label-required` - Required label
- `.form-input` - Input field
- `.form-input-sm` - Small input
- `.form-input-lg` - Large input
- `.form-input-valid` - Valid state
- `.form-input-invalid` - Invalid state
- `.form-help` - Help text
- `.form-error` - Error message

**Usage:**

```razor
<!-- Basic input -->
<WfInput Label="Email" 
         Type="email"
         @bind-Value="email"
         Placeholder="Enter your email" />

<!-- With validation -->
<WfInput Label="Password" 
         Type="password"
         @bind-Value="password"
         State="@(password.Length >= 8 ? WfInput.ValidationState.Valid : WfInput.ValidationState.Invalid)"
         ErrorMessage="Password must be at least 8 characters" />

<!-- Required field -->
<WfInput Label="Username" 
         @bind-Value="username"
         Required="true"
         HelpText="Choose a unique username" />

<!-- Different sizes -->
<WfInput Size="WfInput.InputSize.Small" @bind-Value="small" />
<WfInput Size="WfInput.InputSize.Large" @bind-Value="large" />

<!-- Disabled/Readonly -->
<WfInput Disabled="true" Value="Cannot edit" />
<WfInput ReadOnly="true" Value="Read only" />

@code {
    private string email = "";
    private string password = "";
    private string username = "";
}
```

---

### WfTextarea

**Purpose**: Multi-line text input.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Value` | `string?` | null | Textarea value (@bind-Value) |
| `ValueChanged` | `EventCallback<string>` | - | Value change event |
| `Label` | `string?` | null | Textarea label |
| `Placeholder` | `string?` | null | Placeholder text |
| `HelpText` | `string?` | null | Help text |
| `ErrorMessage` | `string?` | null | Error message |
| `Rows` | `int` | 4 | Number of rows |
| `Required` | `bool` | false | Required indicator |
| `Disabled` | `bool` | false | Disable textarea |
| `ReadOnly` | `bool` | false | Read-only textarea |
| `State` | `ValidationState` | None | Validation state |
| `ContainerClass` | `string` | "" | Container CSS classes |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**ValidationState Enum:**
- `None` - No validation
- `Valid` - Valid state
- `Invalid` - Invalid state

**Generated CSS Classes:**
- `.form-group` - Form group container
- `.form-label` - Label
- `.form-label-required` - Required label
- `.form-textarea` - Textarea field
- `.form-textarea-valid` - Valid state
- `.form-textarea-invalid` - Invalid state
- `.form-help` - Help text
- `.form-error` - Error message

**Usage:**

```razor
<!-- Basic textarea -->
<WfTextarea Label="Description" 
            @bind-Value="description"
            Placeholder="Enter description..." />

<!-- Custom rows -->
<WfTextarea Label="Comments" 
            @bind-Value="comments"
            Rows="6"
            HelpText="Maximum 500 characters" />

<!-- With validation -->
<WfTextarea Label="Bio" 
            @bind-Value="bio"
            Required="true"
            State="@(bio.Length > 0 ? WfTextarea.ValidationState.Valid : WfTextarea.ValidationState.None)" />

@code {
    private string description = "";
    private string comments = "";
    private string bio = "";
}
```

---

### WfSelect

**Purpose**: Dropdown select input (generic component).

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Value` | `TValue?` | null | Selected value (@bind-Value) |
| `ValueChanged` | `EventCallback<TValue>` | - | Value change event |
| `ChildContent` | `RenderFragment?` | null | Option elements |
| `Label` | `string?` | null | Select label |
| `Placeholder` | `string?` | null | Placeholder option |
| `HelpText` | `string?` | null | Help text |
| `ErrorMessage` | `string?` | null | Error message |
| `Required` | `bool` | false | Required indicator |
| `Disabled` | `bool` | false | Disable select |
| `Size` | `SelectSize` | Medium | Select size |
| `State` | `ValidationState` | None | Validation state |
| `ContainerClass` | `string` | "" | Container CSS classes |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**SelectSize Enum:**
- `Small` - Small select
- `Medium` - Default size
- `Large` - Large select

**ValidationState Enum:**
- `None` - No validation
- `Valid` - Valid state
- `Invalid` - Invalid state

**Generated CSS Classes:**
- `.form-group` - Form group container
- `.form-label` - Label
- `.form-label-required` - Required label
- `.form-select` - Select field
- `.form-select-sm` - Small select
- `.form-select-lg` - Large select
- `.form-select-valid` - Valid state
- `.form-select-invalid` - Invalid state
- `.form-help` - Help text
- `.form-error` - Error message

**Usage:**

```razor
<!-- Basic select -->
<WfSelect Label="Country" @bind-Value="country" TValue="string">
    <option value="">Select a country</option>
    <option value="us">United States</option>
    <option value="uk">United Kingdom</option>
    <option value="ca">Canada</option>
</WfSelect>

<!-- With validation -->
<WfSelect Label="Category" 
          @bind-Value="category"
          TValue="string"
          Required="true"
          State="@(string.IsNullOrEmpty(category) ? WfSelect.ValidationState.Invalid : WfSelect.ValidationState.Valid)"
          ErrorMessage="Please select a category">
    <option value="">Choose...</option>
    <option value="tech">Technology</option>
    <option value="business">Business</option>
</WfSelect>

@code {
    private string country = "";
    private string category = "";
}
```

---

### WfCheckbox

**Purpose**: Checkbox input with label.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Checked` | `bool` | false | Checked state (@bind-Checked) |
| `CheckedChanged` | `EventCallback<bool>` | - | Checked change event |
| `Label` | `string?` | null | Checkbox label |
| `ChildContent` | `RenderFragment?` | null | Custom label content |
| `Disabled` | `bool` | false | Disable checkbox |
| `ContainerClass` | `string` | "" | Container CSS classes |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**
- `.form-checkbox` - Checkbox container

**Usage:**

```razor
<!-- Basic checkbox -->
<WfCheckbox Label="I agree to the terms" @bind-Checked="agreed" />

<!-- With custom content -->
<WfCheckbox @bind-Checked="newsletter">
    <strong>Subscribe</strong> to our newsletter
</WfCheckbox>

<!-- Disabled -->
<WfCheckbox Label="Disabled option" Disabled="true" />

@code {
    private bool agreed = false;
    private bool newsletter = false;
}
```

---

### WfRadio

**Purpose**: Radio button input for mutually exclusive options.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Value` | `string?` | null | Radio value |
| `SelectedValue` | `string?` | null | Selected value (@bind-SelectedValue) |
| `SelectedValueChanged` | `EventCallback<string>` | - | Selection change event |
| `Name` | `string?` | null | Radio group name |
| `Label` | `string?` | null | Radio label |
| `ChildContent` | `RenderFragment?` | null | Custom label content |
| `Disabled` | `bool` | false | Disable radio |
| `ContainerClass` | `string` | "" | Container CSS classes |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**
- `.form-radio` - Radio container

**Usage:**

```razor
<!-- Radio group -->
<WfRadio Name="size" Value="small" Label="Small" @bind-SelectedValue="selectedSize" />
<WfRadio Name="size" Value="medium" Label="Medium" @bind-SelectedValue="selectedSize" />
<WfRadio Name="size" Value="large" Label="Large" @bind-SelectedValue="selectedSize" />

@code {
    private string selectedSize = "medium";
}
```

---

### WfSwitch

**Purpose**: Toggle switch input.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Checked` | `bool` | false | Switch state (@bind-Checked) |
| `CheckedChanged` | `EventCallback<bool>` | - | State change event |
| `Label` | `string?` | null | Switch label |
| `ChildContent` | `RenderFragment?` | null | Custom label content |
| `Disabled` | `bool` | false | Disable switch |
| `ContainerClass` | `string` | "" | Container CSS classes |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**
- `.form-switch` - Switch container

**Usage:**

```razor
<!-- Basic switch -->
<WfSwitch Label="Enable notifications" @bind-Checked="notifications" />

<!-- Disabled -->
<WfSwitch Label="Disabled" Disabled="true" />

<!-- Settings example -->
<WfCard Title="Settings">
    <WfSwitch Label="Dark Mode" @bind-Checked="darkMode" />
    <WfSwitch Label="Auto-save" @bind-Checked="autoSave" />
</WfCard>

@code {
    private bool notifications = false;
    private bool darkMode = false;
    private bool autoSave = true;
}
```

---

### WfRange

**Purpose**: Range slider input.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Value` | `int` | 0 | Slider value (@bind-Value) |
| `ValueChanged` | `EventCallback<int>` | - | Value change event |
| `Label` | `string?` | null | Slider label |
| `HelpText` | `string?` | null | Help text |
| `Min` | `int` | 0 | Minimum value |
| `Max` | `int` | 100 | Maximum value |
| `Step` | `int` | 1 | Step increment |
| `Disabled` | `bool` | false | Disable slider |
| `ShowValue` | `bool` | false | Display current value |
| `ContainerClass` | `string` | "" | Container CSS classes |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**
- `.form-group` - Form group container
- `.form-label` - Label
- `.form-range` - Range slider
- `.range-value` - Value display
- `.form-help` - Help text

**Usage:**

```razor
<!-- Basic range -->
<WfRange Label="Volume" 
         @bind-Value="volume"
         Min="0"
         Max="100"
         ShowValue="true" />

<!-- Custom range -->
<WfRange Label="Price" 
         @bind-Value="price"
         Min="10"
         Max="1000"
         Step="10"
         ShowValue="true" />

@code {
    private int volume = 75;
    private int price = 100;
}
```

---

### WfInputGroup

**Purpose**: Input with prepended/appended content.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Input element |
| `PrependContent` | `RenderFragment?` | null | Custom prepend content |
| `AppendContent` | `RenderFragment?` | null | Custom append content |
| `PrependText` | `string?` | null | Prepend text |
| `AppendText` | `string?` | null | Append text |
| `Label` | `string?` | null | Group label |
| `HelpText` | `string?` | null | Help text |
| `ContainerClass` | `string` | "" | Container CSS classes |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**
- `.form-group` - Form group container
- `.form-label` - Label
- `.input-group` - Input group
- `.input-group-prepend` - Prepend container
- `.input-group-append` - Append container
- `.input-group-text` - Prepend/append text
- `.form-help` - Help text

**Usage:**

```razor
<!-- Prepend text -->
<WfInputGroup Label="Website" PrependText="https://">
    <input type="text" class="form-input" @bind="website" />
</WfInputGroup>

<!-- Append text -->
<WfInputGroup Label="Email" AppendText="@example.com">
    <input type="text" class="form-input" @bind="emailPrefix" />
</WfInputGroup>

<!-- Both prepend and append -->
<WfInputGroup Label="Price" PrependText="$" AppendText="USD">
    <input type="text" class="form-input" @bind="price" />
</WfInputGroup>

@code {
    private string website = "";
    private string emailPrefix = "";
    private string price = "";
}
```

---

### WfRichTextEditor

**Purpose**: WYSIWYG rich text editor.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Content` | `string` | "" | Editor content (HTML) |
| `ContentChanged` | `EventCallback<string>` | - | Content change event |
| `Height` | `EditorHeight` | Medium | Editor height |
| `ShowToolbar` | `bool` | true | Display toolbar |
| `ShowCharCount` | `bool` | true | Display character count |
| `Disabled` | `bool` | false | Disable editor |
| `Placeholder` | `string` | "Start typing..." | Placeholder text |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**EditorHeight Enum:**
- `Small` - 150px min height
- `Medium` - 200px min height
- `Large` - 300px min height
- `ExtraLarge` - 400px min height

**Generated CSS Classes:**
- `.richtext-container` - Container
- `.richtext-height-sm` - Small height
- `.richtext-height-md` - Medium height
- `.richtext-height-lg` - Large height
- `.richtext-height-xl` - Extra large height
- `.richtext-disabled` - Disabled state
- `.richtext-toolbar` - Toolbar
- `.richtext-editor` - Editor area
- `.richtext-footer` - Footer
- `.richtext-char-count` - Character count

**Toolbar Features:**
- Bold, Italic, Underline
- Headings (H1, H2) and Paragraphs
- Bulleted and numbered lists
- Link insertion
- Clear formatting

**Usage:**

```razor
<!-- Basic editor -->
<WfRichTextEditor @bind-Content="content"
                  Height="WfRichTextEditor.EditorHeight.Medium"
                  ShowToolbar="true"
                  ShowCharCount="true" />

<!-- Large editor -->
<WfRichTextEditor @bind-Content="blogPost"
                  Height="WfRichTextEditor.EditorHeight.Large"
                  Placeholder="Write your blog post..." />

@code {
    private string content = "";
    private string blogPost = "";
}
```

**Note:** Rich text editor requires minimal JavaScript for `execCommand` functionality.

---

## Display Components

### WfCard

**Purpose**: Card container with header, body, and footer.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Card body content |
| `HeaderContent` | `RenderFragment?` | null | Custom header content |
| `FooterContent` | `RenderFragment?` | null | Footer content |
| `Title` | `string?` | null | Card title |
| `Subtitle` | `string?` | null | Card subtitle |
| `Icon` | `string?` | null | Icon character |
| `Variant` | `CardVariant` | Default | Color variant |
| `Accent` | `bool` | false | Show accent border |
| `AccentColorType` | `AccentColor` | Primary | Accent border color |
| `Clickable` | `bool` | false | Clickable card |
| `Horizontal` | `bool` | false | Horizontal layout |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**CardVariant Enum:**
- `Default` - Default styling
- `Primary` - Blue accent
- `Success` - Green accent
- `Warning` - Orange accent
- `Error` - Red accent

**AccentColor Enum:**
- `Primary` - Blue accent
- `Success` - Green accent
- `Warning` - Orange accent
- `Error` - Red accent

**Generated CSS Classes:**
- `.card` - Base card
- `.card-accent` - Accent border (blue)
- `.card-accent-green` - Green accent
- `.card-accent-orange` - Orange accent
- `.card-accent-red` - Red accent
- `.card-clickable` - Clickable card
- `.card-horizontal` - Horizontal layout
- `.card-header` - Header
- `.card-header-primary` - Primary header
- `.card-header-success` - Success header
- `.card-header-warning` - Warning header
- `.card-header-error` - Error header
- `.card-title` - Title
- `.card-subtitle` - Subtitle
- `.card-body` - Body
- `.card-footer` - Footer
- `.card-icon` - Icon
- `.card-icon-primary` - Primary icon
- `.card-icon-success` - Success icon
- `.card-icon-warning` - Warning icon
- `.card-icon-error` - Error icon

**Usage:**

```razor
<!-- Basic card -->
<WfCard Title="Card Title" Subtitle="Card subtitle">
    <p>Card body content</p>
</WfCard>

<!-- Card with accent -->
<WfCard Accent="true" AccentColorType="WfCard.AccentColor.Success">
    <h4>Success Card</h4>
    <p>Card with green accent border</p>
</WfCard>

<!-- Card with footer -->
<WfCard Title="Product">
    <p>Product description</p>
    <FooterContent>
        <WfButton Size="WfButton.ButtonSize.Small">View Details</WfButton>
    </FooterContent>
</WfCard>

<!-- Card with icon -->
<WfCard Title="Statistics" Icon="📊" Variant="WfCard.CardVariant.Primary">
    <p>View your statistics</p>
</WfCard>
```

---

### WfAlert

**Purpose**: Alert messages for feedback and notifications.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Alert content |
| `Variant` | `AlertVariant` | Primary | Color variant |
| `Accent` | `bool` | false | Accent border |
| `Filled` | `bool` | false | Solid background |
| `Dismissible` | `bool` | false | Show close button |
| `Banner` | `bool` | false | Full-width banner |
| `OnDismiss` | `EventCallback` | - | Dismiss event |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**AlertVariant Enum:**
- `Primary` - Blue accent
- `Success` - Green accent
- `Warning` - Orange accent
- `Error` - Red accent
- `Info` - Blue accent

**Generated CSS Classes:**
- `.alert` - Base alert
- `.alert-primary` - Primary variant
- `.alert-success` - Success variant
- `.alert-warning` - Warning variant
- `.alert-error` - Error variant
- `.alert-info` - Info variant
- `.alert-accent` - Accent border
- `.alert-filled` - Filled background
- `.alert-banner` - Full-width banner
- `.alert-close` - Close button

**Usage:**

```razor
<!-- Success alert -->
<WfAlert Variant="WfAlert.AlertVariant.Success">
    <strong>Success!</strong> Your changes have been saved.
</WfAlert>

<!-- Warning alert -->
<WfAlert Variant="WfAlert.AlertVariant.Warning">
    <strong>Warning:</strong> Please review your input.
</WfAlert>

<!-- Error alert -->
<WfAlert Variant="WfAlert.AlertVariant.Error">
    <strong>Error:</strong> Something went wrong.
</WfAlert>

<!-- Dismissible alert -->
<WfAlert Variant="WfAlert.AlertVariant.Info" 
         Dismissible="true"
         OnDismiss="HandleDismiss">
    You can close this alert.
</WfAlert>

<!-- Filled alert -->
<WfAlert Variant="WfAlert.AlertVariant.Success" Filled="true">
    Filled success alert
</WfAlert>

@code {
    private void HandleDismiss()
    {
        // Handle dismiss
    }
}
```

---

### WfBadge

**Purpose**: Badges, tags, and status indicators.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Badge content |
| `Variant` | `BadgeVariant` | Default | Color variant |
| `Size` | `BadgeSize` | Medium | Badge size |
| `Filled` | `bool` | false | Solid background |
| `Pill` | `bool` | false | Pill shape |
| `IsTag` | `bool` | false | Render as tag |
| `IsStatus` | `bool` | false | Render as status |
| `ShowDot` | `bool` | true | Show status dot |
| `Pulse` | `bool` | false | Animate status dot |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**BadgeVariant Enum:**
- `Default` - Default styling
- `Primary` - Blue accent
- `Success` - Green accent
- `Warning` - Orange accent
- `Error` - Red accent
- `Info` - Blue accent

**BadgeSize Enum:**
- `Small` - Small badge
- `Medium` - Default size
- `Large` - Large badge

**Generated CSS Classes:**
- `.badge` - Base badge
- `.badge-primary` - Primary variant
- `.badge-success` - Success variant
- `.badge-warning` - Warning variant
- `.badge-error` - Error variant
- `.badge-info` - Info variant
- `.badge-sm` - Small size
- `.badge-lg` - Large size
- `.badge-filled` - Filled background
- `.badge-pill` - Pill shape
- `.tag` - Tag style
- `.tag-primary` - Primary tag
- `.tag-success` - Success tag
- `.tag-warning` - Warning tag
- `.tag-error` - Error tag
- `.tag-info` - Info tag
- `.status` - Status indicator
- `.status-online` - Online status (green)
- `.status-away` - Away status (orange)
- `.status-offline` - Offline status (red)
- `.status-busy` - Busy status (blue)
- `.status-dot` - Status dot
- `.status-dot-pulse` - Pulsing status dot

**Usage:**

```razor
<!-- Basic badges -->
<WfBadge Variant="WfBadge.BadgeVariant.Primary">Primary</WfBadge>
<WfBadge Variant="WfBadge.BadgeVariant.Success">Success</WfBadge>
<WfBadge Variant="WfBadge.BadgeVariant.Warning">Warning</WfBadge>

<!-- Status indicators -->
<WfBadge IsStatus="true" Variant="WfBadge.BadgeVariant.Success">
    Online
</WfBadge>

<WfBadge IsStatus="true" Variant="WfBadge.BadgeVariant.Error">
    Offline
</WfBadge>

<!-- Pulsing status -->
<WfBadge IsStatus="true" 
         Variant="WfBadge.BadgeVariant.Success" 
         Pulse="true">
    Live
</WfBadge>

<!-- Tags -->
<WfBadge IsTag="true" Variant="WfBadge.BadgeVariant.Primary">
    Technology
</WfBadge>

<!-- Pill badges -->
<WfBadge Pill="true" Variant="WfBadge.BadgeVariant.Info">
    New
</WfBadge>

<!-- Filled badges -->
<WfBadge Filled="true" Variant="WfBadge.BadgeVariant.Success">
    Filled
</WfBadge>
```

---

### WfTable

**Purpose**: Data table with optional styling.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Table content (thead, tbody) |
| `Striped` | `bool` | false | Alternate row colors |
| `Hover` | `bool` | false | Hover effect |
| `Bordered` | `bool` | false | Table borders |
| `Compact` | `bool` | false | Compact padding |
| `FixedHeader` | `bool` | false | Fixed header |
| `MobileCards` | `bool` | false | Card layout on mobile |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**
- `.table` - Base table
- `.table-striped` - Striped rows
- `.table-hover` - Hover effect
- `.table-bordered` - Table borders
- `.table-compact` - Compact padding
- `.table-fixed-header` - Fixed header
- `.table-mobile-cards` - Card layout on mobile

**Usage:**

```razor
<WfTable Striped="true" Hover="true">
    <thead>
        <tr>
            <th>Name</th>
            <th>Status</th>
            <th>Actions</th>
        </tr>
    </thead>
    <tbody>
        @foreach (var item in items)
        {
            <tr>
                <td>@item.Name</td>
                <td>
                    <WfBadge Variant="WfBadge.BadgeVariant.Success">
                        @item.Status
                    </WfBadge>
                </td>
                <td>
                    <WfButton Size="WfButton.ButtonSize.Small">Edit</WfButton>
                </td>
            </tr>
        }
    </tbody>
</WfTable>

@code {
    private List<Item> items = new();
    
    class Item
    {
        public string Name { get; set; } = "";
        public string Status { get; set; } = "";
    }
}
```

---

### WfSkeleton

**Purpose**: Loading placeholder component for content with customizable shapes and animations.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Type` | `SkeletonType` | Rectangle | Skeleton shape |
| `Animation` | `SkeletonAnimation` | Wave | Animation style |
| `Size` | `SkeletonSize` | Medium | Predefined size preset |
| `Lines` | `int` | 3 | Number of skeleton lines (for Text type) |
| `Width` | `string?` | null | Custom width (overrides Size) |
| `Height` | `string?` | null | Custom height (overrides Size) |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**SkeletonType Enum:**
- `Circle` - Circular shape (perfect for avatars)
- `Rectangle` - Rectangular shape (default, for general content)
- `Text` - Multiple text line shapes with automatic width variation

**SkeletonAnimation Enum:**
- `Wave` - Wave shimmer animation (default)
- `Pulse` - Pulsing opacity animation
- `None` - No animation (static placeholder)

**SkeletonSize Enum:**
- `Small` - Small skeleton
- `Medium` - Medium skeleton (default)
- `Large` - Large skeleton
- `ExtraLarge` - Extra large skeleton

**Generated CSS Classes:**

- `.skeleton` - Base skeleton class
- `.skeleton-type-circle` - Circle type
- `.skeleton-type-rectangle` - Rectangle type
- `.skeleton-type-text` - Text type
- `.skeleton-wave` - Wave animation
- `.skeleton-pulse` - Pulse animation
- `.skeleton-none` - No animation
- `.skeleton-sm` - Small size
- `.skeleton-lg` - Large size
- `.skeleton-xl` - Extra large size
- `.skeleton-circle` - Circle element (inner)
- `.skeleton-rectangle` - Rectangle element (inner)
- `.skeleton-text-line` - Individual text line element

**Usage:**
```razor
<!-- Basic rectangle skeleton -->
<WfSkeleton />

<!-- Circle skeleton for avatar -->
<WfSkeleton Type="WfSkeleton.SkeletonType.Circle" 
            Size="WfSkeleton.SkeletonSize.Large" />

<!-- Custom sized circle -->
<WfSkeleton Type="WfSkeleton.SkeletonType.Circle" 
            Height="80px" 
            Width="80px" />

<!-- Text skeleton with 5 lines -->
<WfSkeleton Type="WfSkeleton.SkeletonType.Text" 
            Lines="5" />

<!-- Pulse animation instead of wave -->
<WfSkeleton Animation="WfSkeleton.SkeletonAnimation.Pulse"
            Height="200px" />

<!-- Static skeleton (no animation) -->
<WfSkeleton Animation="WfSkeleton.SkeletonAnimation.None"
            Height="100px" />

<!-- Loading card skeleton -->
<WfCard>
    <div style="display: flex; gap: 1rem; margin-bottom: 1rem;">
        <WfSkeleton Type="WfSkeleton.SkeletonType.Circle" 
                    Width="60px" 
                    Height="60px" />
        <div style="flex: 1;">
            <WfSkeleton Height="24px" Width="40%" />
            <WfSkeleton Height="16px" Width="60%" />
        </div>
    </div>
    <WfSkeleton Type="WfSkeleton.SkeletonType.Text" Lines="4" />
</WfCard>

<!-- Loading state with custom dimensions -->
@if (isLoading)
{
    <WfSkeleton Type="WfSkeleton.SkeletonType.Rectangle"
                Height="200px"
                Width="100%" />
}
else
{
    <WfCard>
        <img src="@imageUrl" alt="Content" />
        <p>@content</p>
    </WfCard>
}

<!-- User profile skeleton -->
<div class="profile-skeleton">
    <WfSkeleton Type="WfSkeleton.SkeletonType.Circle" 
                Width="120px" 
                Height="120px" />
    <WfSkeleton Height="32px" Width="200px" />
    <WfSkeleton Type="WfSkeleton.SkeletonType.Text" Lines="2" />
</div>

<!-- List of items skeleton -->
@for (int i = 0; i < 5; i++)
{
    <div class="list-item-skeleton" style="margin-bottom: 1rem;">
        <WfSkeleton Type="WfSkeleton.SkeletonType.Circle" 
                    Width="40px" 
                    Height="40px" />
        <WfSkeleton Height="20px" Width="70%" />
    </div>
}

@code {
    private bool isLoading = true;
    private string content = "Loaded content";
    private string imageUrl = "/path/to/image.jpg";
}
```

**Notes:**
- Use `Type="Text"` for paragraph-like content placeholders. The last line is automatically 80% width for a more natural appearance.
- `Width` and `Height` parameters override the `Size` preset for custom dimensions.
- The `Animation` parameter controls the visual feedback style - `Wave` provides a shimmer effect, `Pulse` provides a breathing effect, and `None` creates a static placeholder.
- For circle skeletons representing avatars, ensure `Width` and `Height` are equal for a perfect circle.
- Combine multiple skeleton elements with flexbox or grid layouts to create complex loading states.
- All animations are pure CSS with no JavaScript dependencies.

## Data Visualization

### WfPieChart

**Purpose**: SVG pie chart for proportional data.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Title` | `string?` | null | Chart title |
| `Subtitle` | `string?` | null | Chart subtitle |
| `Data` | `List<ChartDataPoint>` | new() | Chart data |
| `Size` | `ChartSize` | Medium | Chart size |
| `ShowLegend` | `bool` | true | Display legend |
| `ShowCenterLabel` | `bool` | false | Display center label |
| `CenterLabel` | `string` | "Total" | Center label text |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**ChartSize Enum:**
- `Small` - Small chart
- `Medium` - Default size
- `Large` - Large chart
- `ExtraLarge` - Extra large chart

**ChartDataPoint Class:**
```csharp
public class ChartDataPoint
{
    public string Label { get; set; } = "";
    public double Value { get; set; }
    public string Color { get; set; } = "";
}
```

**Generated CSS Classes:**
- `.chart` - Base chart
- `.pie-chart` - Pie chart
- `.chart-sm` - Small size
- `.chart-md` - Medium size
- `.chart-lg` - Large size
- `.chart-xl` - Extra large size
- `.chart-header` - Header
- `.chart-title` - Title
- `.chart-subtitle` - Subtitle
- `.chart-container` - Container
- `.pie-chart-svg` - SVG element
- `.pie-slice` - Pie slice
- `.pie-chart-center-label` - Center label
- `.chart-legend` - Legend
- `.chart-legend-item` - Legend item
- `.chart-legend-color` - Legend color
- `.chart-legend-label` - Legend label
- `.chart-legend-value` - Legend value

**Usage:**

```razor
<WfPieChart Title="Sales Distribution"
            Subtitle="Q4 2024"
            Data="salesData"
            Size="WfPieChart.ChartSize.Medium"
            ShowLegend="true" />

@code {
    private List<WfPieChart.ChartDataPoint> salesData = new()
    {
        new() { Label = "Product A", Value = 30 },
        new() { Label = "Product B", Value = 50 },
        new() { Label = "Product C", Value = 20 }
    };
}
```

---

### WfBarChart

**Purpose**: Vertical or horizontal bar chart.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Title` | `string?` | null | Chart title |
| `Subtitle` | `string?` | null | Chart subtitle |
| `Data` | `List<ChartDataPoint>` | new() | Chart data |
| `Size` | `ChartSize` | Medium | Chart size |
| `ShowLegend` | `bool` | false | Display legend |
| `ShowValues` | `bool` | true | Display values on bars |
| `Horizontal` | `bool` | false | Horizontal bars |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**ChartSize Enum:**
- `Small` - Small chart
- `Medium` - Default size
- `Large` - Large chart
- `ExtraLarge` - Extra large chart

**Generated CSS Classes:**
- `.chart` - Base chart
- `.bar-chart-container` - Bar chart container
- `.bar-chart-horizontal` - Horizontal bars
- `.chart-sm` - Small size
- `.chart-md` - Medium size
- `.chart-lg` - Large size
- `.chart-xl` - Extra large size
- `.bar-chart` - Bar chart
- `.bar-chart-row` - Row (horizontal)
- `.bar-chart-label` - Label
- `.bar-chart-bar-container` - Bar container
- `.bar-chart-bar` - Bar
- `.bar-chart-value` - Value
- `.bar-chart-vertical` - Vertical container
- `.bar-chart-column` - Column (vertical)
- `.bar-chart-bar-wrapper` - Bar wrapper
- `.bar-chart-bar-vertical` - Vertical bar
- `.bar-chart-value-vertical` - Vertical value
- `.bar-chart-label-vertical` - Vertical label

**Usage:**

```razor
<!-- Vertical bars -->
<WfBarChart Title="Monthly Revenue"
            Subtitle="2024"
            Data="revenueData"
            ShowValues="true"
            Horizontal="false" />

<!-- Horizontal bars -->
<WfBarChart Title="Top Products"
            Data="productData"
            Horizontal="true"
            ShowLegend="true" />

@code {
    private List<WfBarChart.ChartDataPoint> revenueData = new()
    {
        new() { Label = "Jan", Value = 1200 },
        new() { Label = "Feb", Value = 1500 },
        new() { Label = "Mar", Value = 1800 }
    };
}
```

---

### WfDoughnutChart

**Purpose**: Doughnut chart with hollow center.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Title` | `string?` | null | Chart title |
| `Subtitle` | `string?` | null | Chart subtitle |
| `Data` | `List<ChartDataPoint>` | new() | Chart data |
| `Size` | `ChartSize` | Medium | Chart size |
| `ShowLegend` | `bool` | true | Display legend |
| `ShowCenterLabel` | `bool` | true | Display center label |
| `CenterLabel` | `string` | "Total" | Center label text |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**ChartSize Enum:**
- `Small` - Small chart
- `Medium` - Default size
- `Large` - Large chart
- `ExtraLarge` - Extra large chart

**Generated CSS Classes:**
- `.chart` - Base chart
- `.doughnut-chart` - Doughnut chart
- `.chart-sm` - Small size
- `.chart-md` - Medium size
- `.chart-lg` - Large size
- `.chart-xl` - Extra large size
- `.doughnut-chart-svg` - SVG element
- `.doughnut-slice` - Doughnut slice
- `.doughnut-chart-center-label` - Center label
- `.doughnut-chart-center-value` - Center value

**Usage:**

```razor
<WfDoughnutChart Title="Budget Allocation"
                 Subtitle="Fiscal Year 2024"
                 Data="budgetData"
                 ShowCenterLabel="true"
                 CenterLabel="Total" />

@code {
    private List<WfDoughnutChart.ChartDataPoint> budgetData = new()
    {
        new() { Label = "Marketing", Value = 35000 },
        new() { Label = "Development", Value = 50000 },
        new() { Label = "Operations", Value = 25000 }
    };
}
```

---

## Navigation Components

### WfNavbar

**Purpose**: Top navigation bar with branding and links.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Navigation content |
| `BrandContent` | `RenderFragment?` | null | Custom brand content |
| `Brand` | `string?` | null | Brand text |
| `BrandHref` | `string` | "#" | Brand link URL |
| `Variant` | `NavbarVariant` | Default | Navbar variant |
| `Fixed` | `bool` | false | Fix to top/bottom |
| `Position` | `FixedPosition` | Top | Fixed position |
| `Sticky` | `bool` | false | Sticky navbar |
| `Fluid` | `bool` | false | Fluid container |
| `Collapsible` | `bool` | true | Enable mobile collapse |
| `BottomNav` | `bool` | false | Bottom mobile navigation |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**NavbarVariant Enum:**
- `Default` - Default styling
- `Dark` - Dark navbar
- `Light` - Light navbar

**FixedPosition Enum:**
- `Top` - Fix to top
- `Bottom` - Fix to bottom

**Generated CSS Classes:**
- `.navbar` - Base navbar
- `.navbar-dark` - Dark variant
- `.navbar-light` - Light variant
- `.navbar-fixed-top` - Fixed to top
- `.navbar-fixed-bottom` - Fixed to bottom
- `.navbar-sticky-top` - Sticky navbar
- `.navbar-bottom-mobile` - Bottom mobile nav
- `.navbar-container` - Container
- `.navbar-bottom-container` - Bottom container
- `.navbar-brand` - Brand
- `.navbar-toggler` - Toggle button
- `.navbar-toggler-icon` - Toggle icon
- `.navbar-collapse` - Collapsible content
- `.navbar-collapsed` - Collapsed state
- `.navbar-overlay` - Mobile overlay

**Usage:**

```razor
<!-- Fixed navbar -->
<WfNavbar Brand="MyApp" Fixed="true" Position="WfNavbar.FixedPosition.Top">
    <div class="navbar-nav">
        <WfNavLink Href="/">Home</WfNavLink>
        <WfNavLink Href="/about">About</WfNavLink>
        <WfNavLink Href="/contact">Contact</WfNavLink>
    </div>
</WfNavbar>

<!-- Bottom mobile navigation -->
<WfNavbar BottomNav="true">
    <WfNavLink Href="/">Home</WfNavLink>
    <WfNavLink Href="/search">Search</WfNavLink>
    <WfNavLink Href="/profile">Profile</WfNavLink>
</WfNavbar>
```

---

### WfNavLink

**Purpose**: Navigation link with active state.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Link content |
| `Href` | `string` | "#" | Link URL |
| `Active` | `bool` | false | Active state |
| `Disabled` | `bool` | false | Disabled state |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**
- `.nav-link` - Base nav link
- `.active` - Active state
- `.disabled` - Disabled state

**Usage:**

```razor
<div class="navbar-nav">
    <WfNavLink Href="/" Active="true">Home</WfNavLink>
    <WfNavLink Href="/products">Products</WfNavLink>
    <WfNavLink Href="/about">About</WfNavLink>
</div>
```

---

### WfBreadcrumb & WfBreadcrumbItem

**Purpose**: Breadcrumb navigation trail.

**WfBreadcrumb Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Breadcrumb items |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**WfBreadcrumbItem Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Item content |
| `Href` | `string?` | null | Item URL |
| `Active` | `bool` | false | Active state |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**
- `.breadcrumb` - Base breadcrumb
- `.breadcrumb-list` - List container
- `.breadcrumb-item` - Breadcrumb item
- `.active` - Active item
- `.breadcrumb-link` - Breadcrumb link

**Usage:**

```razor
<WfBreadcrumb>
    <WfBreadcrumbItem Href="/">Home</WfBreadcrumbItem>
    <WfBreadcrumbItem Href="/products">Products</WfBreadcrumbItem>
    <WfBreadcrumbItem Active="true">Product Details</WfBreadcrumbItem>
</WfBreadcrumb>
```

---

### WfTabs & WfTabItem

**Purpose**: Tabbed navigation with content panels.

**WfTabs Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Tab items |
| `Style` | `TabStyle` | Tabs | Tab style |
| `Vertical` | `bool` | false | Vertical tabs |
| `Fill` | `bool` | false | Equal width tabs |
| `Justified` | `bool` | false | Full width tabs |
| `ActiveIndex` | `int` | 0 | Active tab index (@bind-ActiveIndex) |
| `ActiveIndexChanged` | `EventCallback<int>` | - | Active change event |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**TabStyle Enum:**
- `Tabs` - Standard tabs
- `Pills` - Pill-style tabs

**WfTabItem Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Tab content |
| `Title` | `string` | "Tab" | Tab title |
| `Active` | `bool` | false | Initial active state |
| `Disabled` | `bool` | false | Disabled state |

**Generated CSS Classes:**
- `.wf-tabs-vertical` - Vertical tabs
- `.nav` - Nav container
- `.nav-tabs` - Tabs style
- `.nav-pills` - Pills style
- `.nav-fill` - Equal width
- `.nav-justified` - Full width
- `.nav-item` - Nav item
- `.nav-link` - Nav link
- `.active` - Active tab
- `.disabled` - Disabled tab
- `.tab-content` - Content container
- `.tab-pane` - Content pane

**Usage:**

```razor
<!-- Basic tabs -->
<WfTabs>
    <WfTabItem Title="Dashboard">
        <h4>Dashboard Content</h4>
        <p>View your dashboard metrics.</p>
    </WfTabItem>
    <WfTabItem Title="Settings">
        <h4>Settings Content</h4>
        <p>Configure your preferences.</p>
    </WfTabItem>
</WfTabs>

<!-- Pills style -->
<WfTabs Style="WfTabs.TabStyle.Pills">
    <WfTabItem Title="Profile">Profile content</WfTabItem>
    <WfTabItem Title="Security">Security content</WfTabItem>
</WfTabs>

<!-- Controlled tabs -->
<WfTabs @bind-ActiveIndex="currentTab">
    <WfTabItem Title="Step 1">
        <WfButton OnClick="() => currentTab = 1">Next</WfButton>
    </WfTabItem>
    <WfTabItem Title="Step 2">
        <WfButton OnClick="() => currentTab = 0">Previous</WfButton>
    </WfTabItem>
</WfTabs>

@code {
    private int currentTab = 0;
}
```

---

### WfPagination

**Purpose**: Pagination controls for navigating pages.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `CurrentPage` | `int` | 1 | Current page number |
| `TotalPages` | `int` | 1 | Total number of pages |
| `MaxVisiblePages` | `int` | 5 | Max visible page numbers |
| `ShowPrevious` | `bool` | true | Show previous button |
| `ShowNext` | `bool` | true | Show next button |
| `ShowPages` | `bool` | true | Show page numbers |
| `OnPageChanged` | `EventCallback<int>` | - | Page change event |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**
- `.pager` - Pagination container
- `.pager-list` - List container
- `.pager-item` - Page item
- `.active` - Active page
- `.disabled` - Disabled item
- `.pager-link` - Page link

**Usage:**

```razor
<WfPagination CurrentPage="@currentPage"
              TotalPages="10"
              MaxVisiblePages="5"
              OnPageChanged="HandlePageChange"
              ShowPrevious="true"
              ShowNext="true" />

@code {
    private int currentPage = 1;
    
    private void HandlePageChange(int page)
    {
        currentPage = page;
        // Load page data
    }
}
```

---

### WfDropdown & WfDropdownItem

**Purpose**: Dropdown menu with button trigger.

**WfDropdown Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Dropdown items |
| `ButtonContent` | `RenderFragment?` | null | Custom button content |
| `ButtonText` | `string?` | null | Button text |
| `Variant` | `ButtonVariant` | Default | Button variant |
| `Direction` | `DropdownDirection` | Down | Dropdown direction |
| `Alignment` | `DropdownAlignment` | Left | Dropdown alignment |
| `ShowCaret` | `bool` | true | Show caret icon |
| `MobileBottomSheet` | `bool` | false | Bottom sheet on mobile |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**ButtonVariant Enum:**
- `Default` - Default button
- `Primary` - Blue button
- `Success` - Green button
- `Warning` - Orange button
- `Error` - Red button

**DropdownDirection Enum:**
- `Down` - Drop down
- `Up` - Drop up
- `Start` - Drop to start
- `End` - Drop to end

**DropdownAlignment Enum:**
- `Left` - Left aligned
- `Right` - Right aligned
- `Center` - Center aligned

**WfDropdownItem Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Item content |
| `Href` | `string` | "#" | Item URL |
| `Active` | `bool` | false | Active state |
| `Disabled` | `bool` | false | Disabled state |
| `IsDivider` | `bool` | false | Render as divider |
| `IsHeader` | `bool` | false | Render as header |
| `PreventDefault` | `bool` | true | Prevent default click |
| `OnClick` | `EventCallback` | - | Click event |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**
- `.dropdown` - Dropdown container
- `.dropup` - Drop up
- `.dropstart` - Drop start
- `.dropend` - Drop end
- `.dropdown-open` - Open state
- `.dropdown-toggle` - Toggle button
- `.dropdown-caret` - Caret icon
- `.dropdown-menu` - Menu container
- `.dropdown-menu-right` - Right aligned
- `.dropdown-menu-center` - Center aligned
- `.show` - Visible menu
- `.dropdown-mobile-bottom` - Mobile bottom sheet
- `.dropdown-item` - Menu item
- `.active` - Active item
- `.disabled` - Disabled item
- `.dropdown-divider` - Divider
- `.dropdown-header` - Header

**Usage:**

```razor
<WfDropdown ButtonText="Options" 
            Variant="WfDropdown.ButtonVariant.Primary">
    <WfDropdownItem>Edit</WfDropdownItem>
    <WfDropdownItem>Delete</WfDropdownItem>
    <WfDropdownItem IsDivider="true" />
    <WfDropdownItem>Archive</WfDropdownItem>
</WfDropdown>

<!-- With click handlers -->
<WfDropdown ButtonText="Actions">
    <WfDropdownItem OnClick="HandleEdit">Edit</WfDropdownItem>
    <WfDropdownItem OnClick="HandleDelete">Delete</WfDropdownItem>
</WfDropdown>

@code {
    private void HandleEdit() { }
    private void HandleDelete() { }
}
```

---

### WfAccordion

**Purpose**: Collapsible accordion sections.

**WfAccordion Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Accordion items |
| `AllowMultiple` | `bool` | false | Allow multiple open |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

### WfAccordionItem

**Purpose**: Individual accordion panel with support for icons, events, and disabled state.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Panel content |
| `Title` | `string?` | null | Panel title text |
| `TitleContent` | `RenderFragment?` | null | Content rendered before the title (e.g., icons) |
| `IsExpanded` | `bool` | false | Initial expanded state |
| `Disabled` | `bool` | false | Disables interaction with the item |
| `OnToggle` | `EventCallback<bool>` | - | Event fired when item is toggled, passes expanded state |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**

- `.accordion-item` - Base item class
- `.accordion-item-expanded` - Applied when item is expanded
- `.accordion-item-disabled` - Applied when item is disabled
- `.accordion-header` - Header section wrapper
- `.accordion-button` - Button element for toggling
- `.accordion-icon` - Icon section (+ or −)
- `.accordion-body` - Content section (only rendered when expanded)

**Usage:**
```razor
<!-- Basic Usage -->
<WfAccordion>
    <WfAccordionItem Title="Getting Started" IsExpanded="true">
        <p>Welcome to our guide. Here's how to get started...</p>
    </WfAccordionItem>
    <WfAccordionItem Title="Advanced Topics">
        <p>Learn about advanced features...</p>
    </WfAccordionItem>
</WfAccordion>

<!-- With Icons -->
<WfAccordion>
    <WfAccordionItem Title="Dashboard">
        <TitleContent>
            <WfIcon Category="WfIcon.IconCategory.Interface" Name="Dashboard" />
        </TitleContent>
        <ChildContent>
            <p>View your dashboard statistics.</p>
        </ChildContent>
    </WfAccordionItem>
</WfAccordion>

<!-- With Event Handler -->
<WfAccordionItem Title="Settings" 
                 IsExpanded="@isExpanded" 
                 OnToggle="HandleToggle">
    <p>Configure your preferences.</p>
</WfAccordionItem>

@code {
    private bool isExpanded = false;
    
    private void HandleToggle(bool expanded)
    {
        isExpanded = expanded;
        // Handle toggle logic
    }
}

<!-- Disabled Item -->
<WfAccordionItem Title="Coming Soon" Disabled="true">
    <p>This feature is not yet available.</p>
</WfAccordionItem>
```

**Notes:**
- The `IsExpanded` parameter controls the initial state. Use two-way binding with event handlers for dynamic control.
- When `Disabled` is true, the item cannot be toggled and receives disabled styling.
- The `OnToggle` callback receives the new expanded state as a boolean parameter.
- `TitleContent` is useful for adding icons or badges before the title text.

---

## Picker Components

### WfColorPicker

**Purpose**: Color picker with preset colors and custom color selection.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Value` | `string?` | "#4a9eff" | Color value (hex format) |
| `ValueChanged` | `EventCallback<string>` | - | Value changed event |
| `Label` | `string?` | null | Picker label |
| `Placeholder` | `string?` | "#000000" | Placeholder text |
| `HelpText` | `string?` | null | Help text |
| `ErrorMessage` | `string?` | null | Error message |
| `Required` | `bool` | false | Required field indicator |
| `Disabled` | `bool` | false | Disabled state |
| `ReadOnly` | `bool` | false | Read-only state |
| `AllowCustom` | `bool` | true | Allow custom color input |
| `Size` | `PickerSize` | Medium | Picker size |
| `State` | `ValidationState` | None | Validation state |
| `ContainerClass` | `string` | "" | Additional container class |
| `CustomPresets` | `List<string>?` | null | Custom preset colors |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**PickerSize Enum:**
- `Small` - Small picker
- `Medium` - Medium picker
- `Large` - Large picker

**ValidationState Enum:**
- `None` - No validation state
- `Valid` - Valid color
- `Invalid` - Invalid color

**Default Preset Colors:**
```csharp
#1a1a1a, #404040, #808080, #e0e0e0,
#4a9eff, #4ade80, #fbbf24, #f87171,
#a78bfa, #fb923c, #ec4899, #14b8a6
```

**Generated CSS Classes:**
- `.color-picker` - Base color picker class
- `.color-picker-sm`, `.color-picker-lg` - Size classes
- `.color-picker-valid` - Valid state
- `.color-picker-invalid` - Invalid state
- `.color-picker.open` - Open state

**Usage:**

```razor
<!-- Basic color picker -->
<WfColorPicker @bind-Value="themeColor"
               Label="Theme Color" />

<!-- Color picker without custom input -->
<WfColorPicker @bind-Value="accentColor"
               Label="Accent Color"
               AllowCustom="false" />

<!-- Color picker with custom presets -->
<WfColorPicker @bind-Value="brandColor"
               Label="Brand Color"
               CustomPresets="@brandColors"
               HelpText="Select your brand color" />

<!-- Color picker with validation -->
<WfColorPicker @bind-Value="backgroundColor"
               Label="Background Color"
               State="@(IsValidColor(backgroundColor) ? WfColorPicker.ValidationState.Valid : WfColorPicker.ValidationState.Invalid)"
               ErrorMessage="Please select a valid color" />

@code {
    private string themeColor = "#4a9eff";
    private string accentColor = "#4ade80";
    private string brandColor = "#4a9eff";
    private string backgroundColor = "#1a1a1a";
    
    private List<string> brandColors = new List<string>
    {
        "#4a9eff", "#2563eb", "#1e40af", "#1e3a8a",
        "#4ade80", "#22c55e", "#16a34a", "#15803d"
    };
    
    private bool IsValidColor(string color)
    {
        return !string.IsNullOrEmpty(color) && color.StartsWith("#");
    }
}
```

---

### WfDatePicker

**Purpose**: Calendar-based date picker with month/year navigation.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `SelectedDate` | `DateTime?` | null | Selected date |
| `SelectedDateChanged` | `EventCallback<DateTime?>` | - | Date changed event |
| `Label` | `string?` | null | Picker label |
| `Placeholder` | `string?` | "Select date" | Placeholder text |
| `HelpText` | `string?` | null | Help text |
| `ErrorMessage` | `string?` | null | Error message |
| `Required` | `bool` | false | Required field indicator |
| `Disabled` | `bool` | false | Disabled state |
| `MinDate` | `DateTime?` | null | Minimum selectable date |
| `MaxDate` | `DateTime?` | null | Maximum selectable date |
| `DisplayFormat` | `string` | "MM/dd/yyyy" | Date display format |
| `Size` | `PickerSize` | Medium | Picker size |
| `State` | `ValidationState` | None | Validation state |
| `ContainerClass` | `string` | "" | Additional container class |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**PickerSize Enum:**
- `Small` - Small picker
- `Medium` - Medium picker
- `Large` - Large picker

**ValidationState Enum:**
- `None` - No validation state
- `Valid` - Valid date
- `Invalid` - Invalid date

**Generated CSS Classes:**
- `.date-picker` - Base date picker class
- `.date-picker-sm`, `.date-picker-lg` - Size classes
- `.date-picker-valid` - Valid state
- `.date-picker-invalid` - Invalid state
- `.date-picker.open` - Open state

**Usage:**

```razor
<!-- Basic date picker -->
<WfDatePicker @bind-SelectedDate="birthDate"
              Label="Birth Date" />

<!-- Date picker with constraints -->
<WfDatePicker @bind-SelectedDate="appointmentDate"
              Label="Appointment Date"
              MinDate="@DateTime.Today"
              MaxDate="@DateTime.Today.AddMonths(3)"
              HelpText="Select a date within the next 3 months" />

<!-- Date picker with custom format -->
<WfDatePicker @bind-SelectedDate="eventDate"
              Label="Event Date"
              DisplayFormat="dd/MM/yyyy" />

<!-- Date picker with validation -->
<WfDatePicker @bind-SelectedDate="deadline"
              Label="Deadline"
              Required="true"
              State="@(deadline.HasValue ? WfDatePicker.ValidationState.Valid : WfDatePicker.ValidationState.Invalid)"
              ErrorMessage="Please select a deadline" />

@code {
    private DateTime? birthDate;
    private DateTime? appointmentDate;
    private DateTime? eventDate;
    private DateTime? deadline;
}
```

---

### WfDateRangePicker

**Purpose**: Dual-calendar date range picker for selecting start and end dates.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `StartDate` | `DateTime?` | null | Range start date |
| `StartDateChanged` | `EventCallback<DateTime?>` | - | Start date changed event |
| `EndDate` | `DateTime?` | null | Range end date |
| `EndDateChanged` | `EventCallback<DateTime?>` | - | End date changed event |
| `Label` | `string?` | null | Picker label |
| `Placeholder` | `string?` | "Select date range" | Placeholder text |
| `HelpText` | `string?` | null | Help text |
| `ErrorMessage` | `string?` | null | Error message |
| `Required` | `bool` | false | Required field indicator |
| `Disabled` | `bool` | false | Disabled state |
| `MinDate` | `DateTime?` | null | Minimum selectable date |
| `MaxDate` | `DateTime?` | null | Maximum selectable date |
| `DisplayFormat` | `string` | "MM/dd/yyyy" | Date display format |
| `Size` | `PickerSize` | Medium | Picker size |
| `State` | `ValidationState` | None | Validation state |
| `ContainerClass` | `string` | "" | Additional container class |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**PickerSize Enum:**
- `Small` - Small picker
- `Medium` - Medium picker
- `Large` - Large picker

**ValidationState Enum:**
- `None` - No validation state
- `Valid` - Valid date range
- `Invalid` - Invalid date range

**Generated CSS Classes:**
- `.date-range-picker` - Base date range picker class
- `.date-range-picker-sm`, `.date-range-picker-lg` - Size classes
- `.date-range-picker-valid` - Valid state
- `.date-range-picker-invalid` - Invalid state
- `.date-range-picker.open` - Open state

**Usage:**

```razor
<!-- Basic date range picker -->
<WfDateRangePicker @bind-StartDate="tripStart"
                   @bind-EndDate="tripEnd"
                   Label="Trip Dates" />

<!-- Date range picker with constraints -->
<WfDateRangePicker @bind-StartDate="projectStart"
                   @bind-EndDate="projectEnd"
                   Label="Project Timeline"
                   MinDate="@DateTime.Today"
                   MaxDate="@DateTime.Today.AddYears(2)"
                   HelpText="Select project start and end dates" />

<!-- Date range picker with validation -->
<WfDateRangePicker @bind-StartDate="campaignStart"
                   @bind-EndDate="campaignEnd"
                   Label="Campaign Period"
                   Required="true"
                   State="@(IsValidDateRange ? WfDateRangePicker.ValidationState.Valid : WfDateRangePicker.ValidationState.Invalid)"
                   ErrorMessage="Please select a valid date range" />

@code {
    private DateTime? tripStart;
    private DateTime? tripEnd;
    private DateTime? projectStart;
    private DateTime? projectEnd;
    private DateTime? campaignStart;
    private DateTime? campaignEnd;
    
    private bool IsValidDateRange => 
        campaignStart.HasValue && 
        campaignEnd.HasValue && 
        campaignEnd >= campaignStart;
}
```

---

### WfTimePicker

**Purpose**: Time picker with hour/minute/second selection and AM/PM support.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `SelectedTime` | `TimeSpan?` | null | Selected time |
| `SelectedTimeChanged` | `EventCallback<TimeSpan?>` | - | Time changed event |
| `Label` | `string?` | null | Picker label |
| `Placeholder` | `string?` | "Select time" | Placeholder text |
| `HelpText` | `string?` | null | Help text |
| `ErrorMessage` | `string?` | null | Error message |
| `Required` | `bool` | false | Required field indicator |
| `Disabled` | `bool` | false | Disabled state |
| `Use24Hour` | `bool` | false | Use 24-hour format |
| `ShowSeconds` | `bool` | false | Show seconds selection |
| `MinuteStep` | `int` | 1 | Minute increment step |
| `Size` | `PickerSize` | Medium | Picker size |
| `State` | `ValidationState` | None | Validation state |
| `ContainerClass` | `string` | "" | Additional container class |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**PickerSize Enum:**
- `Small` - Small picker
- `Medium` - Medium picker
- `Large` - Large picker

**ValidationState Enum:**
- `None` - No validation state
- `Valid` - Valid time
- `Invalid` - Invalid time

**Default Time Presets:**
```csharp
9:00 AM, 12:00 PM, 3:00 PM, 6:00 PM
```

**Generated CSS Classes:**
- `.time-picker` - Base time picker class
- `.time-picker-sm`, `.time-picker-lg` - Size classes
- `.time-picker-valid` - Valid state
- `.time-picker-invalid` - Invalid state
- `.time-picker.open` - Open state

**Usage:**

```razor
<!-- Basic time picker (12-hour format) -->
<WfTimePicker @bind-SelectedTime="meetingTime"
              Label="Meeting Time" />

<!-- 24-hour format time picker -->
<WfTimePicker @bind-SelectedTime="scheduleTime"
              Label="Schedule Time"
              Use24Hour="true" />

<!-- Time picker with seconds -->
<WfTimePicker @bind-SelectedTime="preciseTime"
              Label="Precise Time"
              ShowSeconds="true" />

<!-- Time picker with minute steps -->
<WfTimePicker @bind-SelectedTime="appointmentTime"
              Label="Appointment Time"
              MinuteStep="15"
              HelpText="Select time in 15-minute intervals" />

<!-- Time picker with validation -->
<WfTimePicker @bind-SelectedTime="workTime"
              Label="Work Start Time"
              Required="true"
              State="@(workTime.HasValue ? WfTimePicker.ValidationState.Valid : WfTimePicker.ValidationState.Invalid)"
              ErrorMessage="Please select a time" />

@code {
    private TimeSpan? meetingTime;
    private TimeSpan? scheduleTime;
    private TimeSpan? preciseTime;
    private TimeSpan? appointmentTime;
    private TimeSpan? workTime;
}
```

---

## Overlay Components

### WfModal

**Purpose**: Modal dialog overlay.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Modal body content |
| `HeaderContent` | `RenderFragment?` | null | Custom header content |
| `FooterContent` | `RenderFragment?` | null | Footer content |
| `Title` | `string?` | null | Modal title |
| `IsVisible` | `bool` | false | Visibility state (@bind-IsVisible) |
| `IsVisibleChanged` | `EventCallback<bool>` | - | Visibility change event |
| `Size` | `ModalSize` | Medium | Modal size |
| `Centered` | `bool` | false | Center modal vertically |
| `Scrollable` | `bool` | false | Scrollable body |
| `FullScreen` | `bool` | false | Full screen modal |
| `FullScreenMobile` | `bool` | false | Full screen on mobile |
| `BottomSheet` | `bool` | false | Bottom sheet style |
| `ShowCloseButton` | `bool` | true | Show close button |
| `CloseOnBackdropClick` | `bool` | true | Close on backdrop click |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**ModalSize Enum:**
- `Small` - Small modal
- `Medium` - Default size
- `Large` - Large modal
- `ExtraLarge` - Extra large modal

**Generated CSS Classes:**
- `.modal` - Modal overlay
- `.show` - Visible modal
- `.modal-dialog` - Dialog container
- `.modal-sm` - Small size
- `.modal-lg` - Large size
- `.modal-xl` - Extra large size
- `.modal-dialog-centered` - Centered
- `.modal-dialog-scrollable` - Scrollable
- `.modal-fullscreen` - Full screen
- `.modal-dialog-fullscreen-mobile` - Full screen on mobile
- `.modal-bottom-sheet` - Bottom sheet
- `.modal-content` - Content wrapper
- `.modal-header` - Header
- `.modal-title` - Title
- `.btn-close` - Close button
- `.modal-body` - Body
- `.modal-footer` - Footer

**Usage:**

```razor
<!-- Trigger button -->
<WfButton Variant="WfButton.ButtonVariant.Primary" 
          OnClick="() => showModal = true">
    Open Modal
</WfButton>

<!-- Modal -->
<WfModal @bind-IsVisible="showModal" 
         Title="Confirm Action"
         Size="WfModal.ModalSize.Medium">
    <ChildContent>
        <p>Are you sure you want to proceed?</p>
    </ChildContent>
    <FooterContent>
        <WfButton OnClick="() => showModal = false">
            Cancel
        </WfButton>
        <WfButton Variant="WfButton.ButtonVariant.Primary" 
                  Filled="true"
                  OnClick="HandleConfirm">
            Confirm
        </WfButton>
    </FooterContent>
</WfModal>

@code {
    private bool showModal = false;
    
    private void HandleConfirm()
    {
        // Handle confirmation
        showModal = false;
    }
}
```

---

### WfToast

**Purpose**: Toast notification service (requires WfToastService).

**Component Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Position` | `ToastPosition` | TopRight | Toast position on screen |

**ToastPosition Enum:**
- `TopLeft` - Top left corner
- `TopCenter` - Top center
- `TopRight` - Top right corner (default)
- `BottomLeft` - Bottom left corner
- `BottomCenter` - Bottom center
- `BottomRight` - Bottom right corner

**ToastNotification Properties:**

| Property | Type | Description |
|----------|------|-------------|
| `Id` | `Guid` | Unique identifier |
| `Title` | `string` | Toast title |
| `Message` | `string` | Toast message |
| `Variant` | `ToastVariant` | Color variant |
| `AutoHideDuration` | `int` | Auto-hide delay (ms), 0 = no auto-hide |
| `Dismissible` | `bool` | Show close button |

**ToastVariant Enum:**
- `Primary` - Blue accent
- `Success` - Green accent
- `Warning` - Yellow accent
- `Error` - Red accent
- `Info` - Blue accent

**Service Methods:**

```csharp
// Show methods
void ShowToast(ToastNotification notification);
void ShowSuccess(string message, string? title = null, int autoHide = 5000);
void ShowError(string message, string? title = null, int autoHide = 5000);
void ShowWarning(string message, string? title = null, int autoHide = 5000);
void ShowInfo(string message, string? title = null, int autoHide = 5000);

// Management methods
void RemoveToast(Guid id);
void ClearAll();
```

**Generated CSS Classes:**
- `.toast-container` - Container
- `.toast-top-left` - Top left position
- `.toast-top-center` - Top center position
- `.toast-top-right` - Top right position
- `.toast-bottom-left` - Bottom left position
- `.toast-bottom-center` - Bottom center position
- `.toast-bottom-right` - Bottom right position
- `.toast` - Toast element
- `.toast-success` - Success variant
- `.toast-warning` - Warning variant
- `.toast-error` - Error variant
- `.toast-info` - Info variant
- `.toast-header` - Header
- `.toast-title` - Title
- `.toast-close` - Close button
- `.toast-body` - Body

**Usage:**

```razor
@* Add to layout or App.razor *@
@inject ToastService ToastService

<WfToast Position="ToastPosition.TopRight" />

@* In your pages *@
@inject ToastService ToastService

<WfButton OnClick="ShowSuccessToast">Show Success</WfButton>

@code {
    private void ShowSuccessToast()
    {
        ToastService.ShowSuccess("Changes saved successfully!");
    }
    
    private void ShowErrorToast()
    {
        ToastService.ShowError("Failed to save changes", "Error");
    }
    
    private void ShowCustomToast()
    {
        ToastService.ShowToast(new ToastNotification
        {
            Title = "Custom Toast",
            Message = "This is a custom notification",
            Variant = ToastVariant.Warning,
            AutoHideDuration = 0, // Never auto-hide
            Dismissible = true
        });
    }
}
```

---

### WfDialog

**Purpose**: Service-based dialog component (requires WfDialogService).

**Component Usage:**

```razor
@* Add to layout or App.razor *@
@inject DialogService DialogService

<WfDialog />
```

**DialogOptions Properties:**

| Property | Type | Description |
|----------|------|-------------|
| `Title` | `string` | Dialog title |
| `Message` | `string` | Dialog message |
| `Type` | `DialogType` | Dialog type |
| `Variant` | `DialogVariant` | Visual variant |
| `OnConfirm` | `Action?` | Confirm callback |
| `OnCancel` | `Action?` | Cancel callback |
| `OnConfirmWithInput` | `Action<string>?` | Prompt confirm callback |
| `DefaultInputValue` | `string?` | Default prompt value |
| `ConfirmText` | `string` | Confirm button text |
| `CancelText` | `string` | Cancel button text |
| `ShowCancelButton` | `bool` | Show cancel button |

**DialogType Enum:**
- `Alert` - Simple alert with one button
- `Confirmation` - Confirmation with two buttons
- `Prompt` - Input prompt with text field

**DialogVariant Enum:**
- `Info` - Blue accent (default)
- `Success` - Green accent
- `Warning` - Yellow accent
- `Error` - Red accent

**Service Methods:**

```csharp
void ShowDialog(DialogOptions options);
void ShowConfirmation(string title, string message, Action onConfirm, Action? onCancel = null);
void ShowAlert(string title, string message, DialogVariant variant = DialogVariant.Info);
void ShowPrompt(string title, string message, Action<string> onConfirm, string? defaultValue = null);
void HideDialog();
```

**Generated CSS Classes:**
- `.dialog-overlay` - Overlay backdrop
- `.show` - Visible dialog
- `.dialog` - Dialog container
- `.dialog-info` - Info variant
- `.dialog-success` - Success variant
- `.dialog-warning` - Warning variant
- `.dialog-error` - Error variant
- `.dialog-alert` - Alert type
- `.dialog-confirmation` - Confirmation type
- `.dialog-prompt` - Prompt type
- `.dialog-content` - Content wrapper
- `.dialog-header` - Header
- `.dialog-title` - Title
- `.dialog-body` - Body
- `.dialog-message` - Message text
- `.dialog-input` - Prompt input
- `.dialog-footer` - Footer

**Usage:**

```razor
@inject DialogService DialogService

<WfButton OnClick="ShowAlert">Show Alert</WfButton>
<WfButton OnClick="ShowConfirmation">Show Confirmation</WfButton>
<WfButton OnClick="ShowPrompt">Show Prompt</WfButton>

@code {
    private void ShowAlert()
    {
        DialogService.ShowAlert(
            "Success", 
            "Your changes have been saved!",
            DialogVariant.Success
        );
    }
    
    private void ShowConfirmation()
    {
        DialogService.ShowConfirmation(
            "Confirm Delete",
            "Are you sure you want to delete this item?",
            onConfirm: () => {
                // Delete item
            },
            onCancel: () => {
                // Cancelled
            }
        );
    }
    
    private void ShowPrompt()
    {
        DialogService.ShowPrompt(
            "Enter Name",
            "Please provide your name:",
            onConfirm: (value) => {
                Console.WriteLine($"Name: {value}");
            },
            defaultValue: "John Doe"
        );
    }
}
```

---

## Progress & Loading

### WfProgress

**Purpose**: Progress bar indicator.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Value` | `int` | 0 | Progress value (0-100) |
| `Variant` | `ProgressVariant` | Primary | Color variant |
| `Size` | `ProgressSize` | Medium | Progress bar size |
| `ShowLabel` | `bool` | false | Display percentage label |
| `Striped` | `bool` | false | Striped pattern |
| `Animated` | `bool` | false | Animate stripes |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**ProgressVariant Enum:**
- `Primary` - Blue accent
- `Success` - Green accent
- `Warning` - Orange accent
- `Error` - Red accent

**ProgressSize Enum:**
- `Small` - Small progress bar
- `Medium` - Default size
- `Large` - Large progress bar

**Generated CSS Classes:**
- `.progress` - Progress container
- `.progress-sm` - Small size
- `.progress-lg` - Large size
- `.progress-labeled` - With label
- `.progress-bar` - Progress bar
- `.progress-bar-success` - Success variant
- `.progress-bar-warning` - Warning variant
- `.progress-bar-error` - Error variant
- `.progress-bar-striped` - Striped pattern
- `.progress-bar-animated` - Animated stripes
- `.progress-label` - Label

**Usage:**

```razor
<!-- Basic progress -->
<WfProgress Value="75" />

<!-- With label -->
<WfProgress Value="60" ShowLabel="true" />

<!-- Different variants -->
<WfProgress Value="90" Variant="WfProgress.ProgressVariant.Success" />
<WfProgress Value="25" Variant="WfProgress.ProgressVariant.Warning" />

<!-- Striped animated -->
<WfProgress Value="45" 
            Variant="WfProgress.ProgressVariant.Primary"
            Striped="true"
            Animated="true" />

<!-- Different sizes -->
<WfProgress Value="50" Size="WfProgress.ProgressSize.Small" />
<WfProgress Value="70" Size="WfProgress.ProgressSize.Large" />
```

---

### WfSpinner

**Purpose**: Loading spinner indicator with multiple visual styles.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Type` | `SpinnerType` | Spinner | Visual style of the loading indicator |
| `Size` | `SpinnerSize` | Medium | Spinner size |
| `Variant` | `SpinnerVariant` | Primary | Spinner color |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**SpinnerType Enum:**
- `Spinner` - Classic circular spinner
- `LoadingDots` - Three animated dots
- `LoadingBars` - Three animated bars

**SpinnerSize Enum:**
- `Small` - Small spinner (16px)
- `Medium` - Medium spinner (32px)
- `Large` - Large spinner (48px)
- `ExtraLarge` - Extra large spinner (64px)

**SpinnerVariant Enum:**
- `Primary` - Blue spinner (default)
- `Success` - Green spinner
- `Warning` - Yellow/orange spinner
- `Error` - Red spinner

**Generated CSS Classes:**

**For Spinner type:**
- `.spinner` - Base spinner class
- `.spinner-sm` - Small size
- `.spinner-lg` - Large size
- `.spinner-xl` - Extra large size
- `.spinner-success` - Success variant
- `.spinner-warning` - Warning variant
- `.spinner-error` - Error variant

**For LoadingDots type:**
- `.loading-dots` - Container for dots
- `.loading-dot` - Individual dot element

**For LoadingBars type:**
- `.loading-bars` - Container for bars
- `.loading-bar` - Individual bar element

**Usage:**
```razor
<!-- Basic spinner (default circular) -->
<WfSpinner />

<!-- Large circular spinner with success color -->
<WfSpinner Size="WfSpinner.SpinnerSize.Large"
           Variant="WfSpinner.SpinnerVariant.Success" />

<!-- Loading dots style -->
<WfSpinner Type="WfSpinner.SpinnerType.LoadingDots" />

<!-- Loading bars style -->
<WfSpinner Type="WfSpinner.SpinnerType.LoadingBars"
           Size="WfSpinner.SpinnerSize.Large" />

<!-- Extra large error spinner -->
<WfSpinner Size="WfSpinner.SpinnerSize.ExtraLarge"
           Variant="WfSpinner.SpinnerVariant.Error" />

<!-- Conditional loading state -->
@if (isLoading)
{
    <div style="text-align: center; padding: 2rem;">
        <WfSpinner Size="WfSpinner.SpinnerSize.Large" />
        <p>Please wait...</p>
    </div>
}
else
{
    <div>@content</div>
}

<!-- Different spinner types for different contexts -->
<div class="loading-container">
    <h3>Processing Data</h3>
    <WfSpinner Type="WfSpinner.SpinnerType.LoadingBars" 
               Variant="WfSpinner.SpinnerVariant.Primary" />
</div>

<div class="loading-container">
    <h3>Saving Changes</h3>
    <WfSpinner Type="WfSpinner.SpinnerType.LoadingDots" 
               Variant="WfSpinner.SpinnerVariant.Success" />
</div>

@code {
    private bool isLoading = true;
    private string content = "Loaded content";
}
```

**Notes:**
- The `Type` parameter allows you to choose between three different loading animations: circular spinner, animated dots, or animated bars.
- Size and Variant parameters work with all spinner types, though visual representation may vary.
- For centered spinners, wrap the component in a container with appropriate CSS (e.g., `text-align: center` or flexbox centering).
- The spinner does not include a built-in label - add text elements separately for loading messages.
- All spinner types are pure CSS animations with no JavaScript dependencies.

## Media Components

### WfCarousel

**Purpose**: Image carousel/slider container with support for multiple items per view and customizable spacing.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Carousel items (WfCarouselItem components) |
| `ItemsPerView` | `int` | 1 | Number of items visible at once |
| `Size` | `CarouselSize` | Medium | Carousel size preset |
| `ShowControls` | `bool` | true | Show prev/next navigation buttons |
| `ShowIndicators` | `bool` | true | Show slide indicator dots |
| `Loop` | `bool` | true | Enable infinite loop navigation |
| `AutoPlay` | `bool` | false | Automatically advance slides |
| `AutoPlayInterval` | `int` | 3000 | Auto-play interval in milliseconds |
| `Gap` | `double` | 16 | Gap between items in pixels |
| `OnSlideChange` | `EventCallback<int>` | - | Event fired when slide changes, passes current index |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**CarouselSize Enum:**
- `Small` - Small carousel
- `Medium` - Medium carousel (default)
- `Large` - Large carousel
- `ExtraLarge` - Extra large carousel

**Generated CSS Classes:**

- `.carousel` - Base carousel class
- `.carousel-sm`, `.carousel-md`, `.carousel-lg`, `.carousel-xl` - Size variants
- `.carousel-viewport` - Visible area container
- `.carousel-track` - Sliding track containing items
- `.carousel-item` - Individual carousel item wrapper
- `.carousel-control` - Navigation button base class
- `.carousel-control-prev` - Previous button
- `.carousel-control-next` - Next button
- `.carousel-control-icon` - Arrow icon in controls
- `.carousel-indicators` - Indicator dots container
- `.carousel-indicator` - Individual indicator dot
- `.carousel-indicator.active` - Active indicator dot

**Usage:**
```razor
<!-- Basic Carousel -->
<WfCarousel>
    <WfCarouselItem>
        <img src="slide1.jpg" alt="Slide 1" />
        <div class="carousel-caption">
            <h3>First Slide</h3>
            <p>Slide 1 description</p>
        </div>
    </WfCarouselItem>
    <WfCarouselItem>
        <img src="slide2.jpg" alt="Slide 2" />
        <div class="carousel-caption">
            <h3>Second Slide</h3>
            <p>Slide 2 description</p>
        </div>
    </WfCarouselItem>
    <WfCarouselItem>
        <img src="slide3.jpg" alt="Slide 3" />
        <div class="carousel-caption">
            <h3>Third Slide</h3>
            <p>Slide 3 description</p>
        </div>
    </WfCarouselItem>
</WfCarousel>

<!-- Auto-playing Carousel -->
<WfCarousel AutoPlay="true" 
            AutoPlayInterval="5000"
            Loop="true">
    <WfCarouselItem>
        <img src="slide1.jpg" alt="Slide 1" />
    </WfCarouselItem>
    <WfCarouselItem>
        <img src="slide2.jpg" alt="Slide 2" />
    </WfCarouselItem>
</WfCarousel>

<!-- Multiple Items Per View -->
<WfCarousel ItemsPerView="3" 
            Gap="24"
            Size="WfCarousel.CarouselSize.Large">
    <WfCarouselItem>
        <WfCard>Product 1</WfCard>
    </WfCarouselItem>
    <WfCarouselItem>
        <WfCard>Product 2</WfCard>
    </WfCarouselItem>
    <WfCarouselItem>
        <WfCard>Product 3</WfCard>
    </WfCarouselItem>
    <WfCarouselItem>
        <WfCard>Product 4</WfCard>
    </WfCarouselItem>
    <WfCarouselItem>
        <WfCard>Product 5</WfCard>
    </WfCarouselItem>
</WfCarousel>

<!-- Without Controls or Indicators -->
<WfCarousel ShowControls="false" 
            ShowIndicators="false"
            Loop="false">
    <WfCarouselItem>
        <img src="slide1.jpg" alt="Slide 1" />
    </WfCarouselItem>
    <WfCarouselItem>
        <img src="slide2.jpg" alt="Slide 2" />
    </WfCarouselItem>
</WfCarousel>

<!-- With Slide Change Event -->
<WfCarousel OnSlideChange="HandleSlideChange">
    <WfCarouselItem>
        <img src="slide1.jpg" alt="Slide 1" />
    </WfCarouselItem>
    <WfCarouselItem>
        <img src="slide2.jpg" alt="Slide 2" />
    </WfCarouselItem>
    <WfCarouselItem>
        <img src="slide3.jpg" alt="Slide 3" />
    </WfCarouselItem>
</WfCarousel>

<p>Current Slide: @currentSlide</p>

@code {
    private int currentSlide = 0;
    
    private void HandleSlideChange(int index)
    {
        currentSlide = index;
        // Handle slide change logic
    }
}

<!-- Custom Content Carousel -->
<WfCarousel Size="WfCarousel.CarouselSize.ExtraLarge" 
            Gap="32">
    <WfCarouselItem>
        <div style="height: 400px; background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); display: flex; align-items: center; justify-content: center; color: white;">
            <div style="text-align: center;">
                <h2>Welcome</h2>
                <p>Start your journey here</p>
            </div>
        </div>
    </WfCarouselItem>
    <WfCarouselItem>
        <div style="height: 400px; background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%); display: flex; align-items: center; justify-content: center; color: white;">
            <div style="text-align: center;">
                <h2>Explore</h2>
                <p>Discover new features</p>
            </div>
        </div>
    </WfCarouselItem>
</WfCarousel>
```

**Notes:**
- Set `ItemsPerView` to show multiple items simultaneously (useful for product galleries)
- Use `Gap` parameter to control spacing between items (in pixels)
- `Loop` parameter enables infinite scrolling - when reaching the last slide, clicking next returns to the first
- When `Loop` is false, navigation buttons are disabled at the start/end
- The carousel automatically calculates indicator count based on `ItemsPerView` and total items
- `OnSlideChange` event provides the current slide index for tracking purposes
- Controls are disabled (but visible) when at boundaries and Loop is false

---

### WfCarouselItem

**Purpose**: Individual carousel slide that can contain any content.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Slide content (images, cards, custom HTML) |

**Usage:**
```razor
<WfCarousel>
    <!-- Image Slide -->
    <WfCarouselItem>
        <img src="image1.jpg" alt="Image 1" style="width: 100%; height: 400px; object-fit: cover;" />
    </WfCarouselItem>
    
    <!-- Card Slide -->
    <WfCarouselItem>
        <WfCard Title="Product Card">
            <p>Product description goes here</p>
            <WfButton>Learn More</WfButton>
        </WfCard>
    </WfCarouselItem>
    
    <!-- Custom Content Slide -->
    <WfCarouselItem>
        <div style="height: 400px; background: #4a9eff; display: flex; align-items: center; justify-content: center;">
            <div style="text-align: center; color: white;">
                <h2>Custom Content</h2>
                <p>Any HTML content can go here</p>
                <WfButton Variant="WfButton.ButtonVariant.Primary" Filled="true">
                    Get Started
                </WfButton>
            </div>
        </div>
    </WfCarouselItem>
    
    <!-- Video Slide -->
    <WfCarouselItem>
        <video controls style="width: 100%; height: 400px;">
            <source src="video.mp4" type="video/mp4" />
        </video>
    </WfCarouselItem>
</WfCarousel>
```

**Notes:**
- WfCarouselItem is a wrapper component that registers itself with the parent WfCarousel
- Content can be images, videos, cards, or any custom HTML/Blazor components
- Items automatically adjust their width based on the parent carousel's `ItemsPerView` setting
- Each item takes the full width of its allocated space in the carousel track

### WfThumbnail

**Purpose**: Image thumbnail with optional caption, title, and text. Supports multiple display styles.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ImageUrl` | `string?` | null | Image source URL |
| `Alt` | `string?` | null | Image alt text for accessibility |
| `Caption` | `RenderFragment?` | null | Custom caption content (overrides Title and Text) |
| `Title` | `string?` | null | Thumbnail title text |
| `Text` | `string?` | null | Thumbnail description text |
| `Accent` | `bool` | false | Apply accent styling |
| `Clickable` | `bool` | false | Apply clickable/hoverable styling |
| `Circle` | `bool` | false | Display as circular thumbnail |
| `Square` | `bool` | false | Force square aspect ratio |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**
- `.thumbnail` - Base thumbnail class
- `.thumbnail-accent` - Accent styling variant
- `.thumbnail-clickable` - Clickable/hoverable state styling
- `.thumbnail-circle` - Circular shape
- `.thumbnail-square` - Square aspect ratio
- `.thumbnail-caption` - Caption container
- `.thumbnail-title` - Title text element
- `.thumbnail-text` - Description text element

**Usage:**
```razor
<!-- Basic thumbnail -->
<WfThumbnail ImageUrl="product.jpg" 
             Alt="Product" />

<!-- Thumbnail with title and text -->
<WfThumbnail ImageUrl="photo.jpg"
             Alt="Photo"
             Title="Beautiful Landscape"
             Text="Captured in the mountains" />

<!-- Thumbnail with custom caption -->
<WfThumbnail ImageUrl="item.jpg"
             Alt="Item">
    <Caption>
        <h4>Custom Caption</h4>
        <p>With <strong>rich content</strong></p>
        <WfBadge>New</WfBadge>
    </Caption>
</WfThumbnail>

<!-- Circular thumbnail -->
<WfThumbnail ImageUrl="avatar.jpg"
             Alt="User Avatar"
             Circle="true" />

<!-- Square thumbnail with accent -->
<WfThumbnail ImageUrl="banner.jpg"
             Alt="Banner"
             Square="true"
             Accent="true" />

<!-- Clickable thumbnail -->
<WfThumbnail ImageUrl="item.jpg"
             Alt="Item"
             Clickable="true"
             Title="Click me" />

<!-- Combining properties -->
<WfThumbnail ImageUrl="profile.jpg"
             Alt="User Profile"
             Title="John Doe"
             Text="Software Developer"
             Circle="true"
             Clickable="true"
             Accent="true" />
```

**Notes:**
- If `Caption` RenderFragment is provided, it takes precedence over `Title` and `Text`
- Use `Circle="true"` for avatar-style thumbnails
- Use `Square="true"` to enforce 1:1 aspect ratio
- `Clickable="true"` adds hover effects and cursor styling
- `Accent="true"` applies theme-specific accent colors

---

### WfThumbnailGrid

**Purpose**: Responsive grid layout for thumbnails with size presets.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Thumbnail components |
| `Size` | `GridSize` | Medium | Grid size preset (affects columns and spacing) |
| `CustomGap` | `string?` | null | Custom gap spacing (overrides Size preset) |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**GridSize Enum:**
- `Small` - Smaller grid with more columns
- `Medium` - Standard grid layout (default)
- `Large` - Larger grid with fewer columns

**Generated CSS Classes:**
- `.thumbnail-grid` - Base grid class (Medium size)
- `.thumbnail-grid-sm` - Small size variant
- `.thumbnail-grid-lg` - Large size variant

**Usage:**
```razor
<!-- Default medium grid -->
<WfThumbnailGrid>
    <WfThumbnail ImageUrl="img1.jpg" Title="Image 1" />
    <WfThumbnail ImageUrl="img2.jpg" Title="Image 2" />
    <WfThumbnail ImageUrl="img3.jpg" Title="Image 3" />
    <WfThumbnail ImageUrl="img4.jpg" Title="Image 4" />
</WfThumbnailGrid>

<!-- Small grid (more columns) -->
<WfThumbnailGrid Size="WfThumbnailGrid.GridSize.Small">
    <WfThumbnail ImageUrl="img1.jpg" Circle="true" />
    <WfThumbnail ImageUrl="img2.jpg" Circle="true" />
    <WfThumbnail ImageUrl="img3.jpg" Circle="true" />
    <WfThumbnail ImageUrl="img4.jpg" Circle="true" />
    <WfThumbnail ImageUrl="img5.jpg" Circle="true" />
    <WfThumbnail ImageUrl="img6.jpg" Circle="true" />
</WfThumbnailGrid>

<!-- Large grid (fewer columns) -->
<WfThumbnailGrid Size="WfThumbnailGrid.GridSize.Large">
    <WfThumbnail ImageUrl="img1.jpg" 
                 Title="Product 1" 
                 Text="Description"
                 Accent="true" />
    <WfThumbnail ImageUrl="img2.jpg" 
                 Title="Product 2" 
                 Text="Description"
                 Accent="true" />
</WfThumbnailGrid>

<!-- Custom gap spacing -->
<WfThumbnailGrid CustomGap="2rem">
    <WfThumbnail ImageUrl="img1.jpg" Square="true" />
    <WfThumbnail ImageUrl="img2.jpg" Square="true" />
    <WfThumbnail ImageUrl="img3.jpg" Square="true" />
</WfThumbnailGrid>
```

**Notes:**
- The grid is responsive and adjusts column count based on screen size
- `Size` presets control both the number of columns and gap spacing
- Use `CustomGap` to override the default gap spacing for a specific size
- Grid automatically wraps thumbnails to new rows as needed

---

### WfThumbnailList

**Purpose**: Vertical list container for thumbnail list items.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Thumbnail list items (WfThumbnailListItem components) |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**
- `.thumbnail-list` - Base list class

**Usage:**
```razor
<WfThumbnailList>
    <WfThumbnailListItem ImageUrl="user1.jpg" 
                         Alt="User Avatar"
                         Title="John Doe"
                         Description="Administrator" />
    <WfThumbnailListItem ImageUrl="user2.jpg" 
                         Alt="User Avatar"
                         Title="Jane Smith"
                         Description="User" />
    <WfThumbnailListItem ImageUrl="user3.jpg" 
                         Alt="User Avatar"
                         Title="Bob Johnson"
                         Description="Manager" />
</WfThumbnailList>
```

**Notes:**
- Container for WfThumbnailListItem components
- Provides consistent vertical spacing and styling
- Ideal for user lists, product lists, or any vertical thumbnail layout

---

### WfThumbnailListItem

**Purpose**: List item with thumbnail image, title, and optional description or custom content.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ImageUrl` | `string?` | null | Thumbnail image URL |
| `Alt` | `string?` | null | Image alt text for accessibility |
| `Title` | `string?` | null | Item title text |
| `Description` | `string?` | null | Item description text (only shown if ChildContent is null) |
| `ChildContent` | `RenderFragment?` | null | Custom content (overrides Description) |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**
- `.thumbnail-list-item` - Base item class
- `.thumbnail-list-img` - Image container
- `.thumbnail-list-content` - Content area (title and description/custom content)
- `.text-secondary` - Applied to description text

**Usage:**
```razor
<!-- Basic list item with description -->
<WfThumbnailList>
    <WfThumbnailListItem ImageUrl="user.jpg"
                         Alt="User Avatar"
                         Title="John Doe"
                         Description="Administrator" />
</WfThumbnailList>

<!-- List item with custom content -->
<WfThumbnailList>
    <WfThumbnailListItem ImageUrl="product1.jpg"
                         Alt="Product"
                         Title="Premium Widget">
        <div style="display: flex; align-items: center; gap: 0.5rem;">
            <span style="color: var(--color-text-secondary);">$29.99</span>
            <WfBadge Variant="WfBadge.BadgeVariant.Success">In Stock</WfBadge>
        </div>
    </WfThumbnailListItem>
    
    <WfThumbnailListItem ImageUrl="product2.jpg"
                         Alt="Product"
                         Title="Deluxe Gadget">
        <div style="display: flex; align-items: center; gap: 0.5rem;">
            <span style="color: var(--color-text-secondary);">$49.99</span>
            <WfBadge Variant="WfBadge.BadgeVariant.Warning">Low Stock</WfBadge>
        </div>
    </WfThumbnailListItem>
</WfThumbnailList>

<!-- User list with status -->
<WfThumbnailList>
    <WfThumbnailListItem ImageUrl="avatar1.jpg"
                         Alt="User"
                         Title="Alice Johnson">
        <div>
            <p style="margin: 0; color: var(--color-text-secondary); font-size: 0.875rem;">
                Software Engineer
            </p>
            <WfBadge Variant="WfBadge.BadgeVariant.Success" class="mt-xs">Active</WfBadge>
        </div>
    </WfThumbnailListItem>
    
    <WfThumbnailListItem ImageUrl="avatar2.jpg"
                         Alt="User"
                         Title="Bob Smith">
        <div>
            <p style="margin: 0; color: var(--color-text-secondary); font-size: 0.875rem;">
                Product Manager
            </p>
            <WfBadge class="mt-xs">Away</WfBadge>
        </div>
    </WfThumbnailListItem>
</WfThumbnailList>

<!-- Without image -->
<WfThumbnailList>
    <WfThumbnailListItem Title="Item Without Image"
                         Description="This item has no thumbnail" />
</WfThumbnailList>
```

**Notes:**
- If `ChildContent` is provided, it takes precedence over `Description`
- The `Description` parameter provides a simple text description with secondary color styling
- Use `ChildContent` for complex layouts with badges, buttons, or multiple lines of text
- Images are optional - items can display with just title and description
- The component uses flexbox for layout with image on the left and content on the right

---

## Utility Components

### WfDivider

**Purpose**: Horizontal or vertical divider line.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Vertical` | `bool` | false | Vertical divider |
| `ExtraClass` | `string` | "" | Additional CSS classes |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**Generated CSS Classes:**
- `.divider-vertical` - Vertical divider
- (Horizontal uses `<hr>` element)

**Usage:**

```razor
<!-- Horizontal divider -->
<WfDivider />

<!-- Vertical divider -->
<div style="display: flex; align-items: center; gap: 1rem;">
    <span>Left</span>
    <WfDivider Vertical="true" />
    <span>Right</span>
</div>
```

---

### WfLink

**Purpose**: Styled hyperlink component.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ChildContent` | `RenderFragment?` | null | Link content |
| `Href` | `string` | "#" | Link URL |
| `Target` | `string?` | null | Link target |
| `Variant` | `LinkVariant` | Default | Link variant |
| `Underline` | `bool` | false | Show underline |
| `NoUnderline` | `bool` | false | Remove underline |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Pass-through attributes |

**LinkVariant Enum:**
- `Default` - Default styling
- `Primary` - Blue link
- `Secondary` - Secondary link
- `Success` - Green link
- `Warning` - Orange link
- `Error` - Red link

**Generated CSS Classes:**
- `.link-primary` - Primary link
- `.link-secondary` - Secondary link
- `.link-success` - Success link
- `.link-warning` - Warning link
- `.link-error` - Error link
- `.link-underline` - Underlined
- `.link-no-underline` - No underline

**Usage:**

```razor
<!-- Basic link -->
<WfLink Href="/about">About Us</WfLink>

<!-- External link -->
<WfLink Href="https://example.com" Target="_blank">
    External Site
</WfLink>

<!-- Colored links -->
<WfLink Href="#" Variant="WfLink.LinkVariant.Primary">Primary Link</WfLink>
<WfLink Href="#" Variant="WfLink.LinkVariant.Success">Success Link</WfLink>

<!-- With underline -->
<WfLink Href="/contact" Underline="true">Contact</WfLink>
```

---

## Utility Classes

WireFrameUI provides extensive utility classes for rapid styling. These classes follow a consistent naming convention and can be used on any HTML element.

### Spacing Utilities

**Margin Classes:**
```css
/* All sides */
.m-0      /* Remove margins */
.m-xs     /* 0.25rem (4px) */
.m-sm     /* 0.5rem (8px) */
.m-md     /* 1rem (16px) */
.m-lg     /* 1.5rem (24px) */
.m-xl     /* 2rem (32px) */

/* Individual sides */
.mt-{size}  /* Margin top */
.mb-{size}  /* Margin bottom */
.ml-{size}  /* Margin left */
.mr-{size}  /* Margin right */
.ml-auto    /* Auto left margin */
.mr-auto    /* Auto right margin */
```

**Padding Classes:**
```css
/* All sides */
.p-0      /* Remove padding */
.p-xs     /* 0.25rem (4px) */
.p-sm     /* 0.5rem (8px) */
.p-md     /* 1rem (16px) */
.p-lg     /* 1.5rem (24px) */
.p-xl     /* 2rem (32px) */

/* Individual sides */
.pt-{size}  /* Padding top */
.pb-{size}  /* Padding bottom */
.pl-{size}  /* Padding left */
.pr-{size}  /* Padding right */
```

### Text Utilities

**Alignment:**
```css
.text-left
.text-center
.text-right
```

**Sizes:**
```css
.text-xs      /* 0.75rem (12px) */
.text-sm      /* 0.875rem (14px) */
.text-base    /* 1rem (16px) */
.text-lg      /* 1.125rem (18px) */
.text-xl      /* 1.25rem (20px) */
```

**Weights:**
```css
.text-normal      /* 400 */
.text-medium      /* 500 */
.text-semibold    /* 600 */
.text-bold        /* 700 */
```

**Colors:**
```css
.text-primary     /* Primary text color */
.text-secondary   /* Secondary text color */
.text-tertiary    /* Tertiary text color */
.text-blue        /* Blue accent */
.text-green       /* Green accent */
.text-orange      /* Orange accent */
.text-red         /* Red accent */
.text-purple      /* Purple accent */
.text-yellow      /* Yellow accent */
```

**Transform:**
```css
.text-uppercase
.text-lowercase
.text-capitalize
```

**Utilities:**
```css
.text-truncate    /* Truncate with ellipsis */
```

### Background Utilities

```css
.bg-primary       /* Primary background */
.bg-secondary     /* Secondary background */
.bg-tertiary      /* Tertiary background */
```

### Border Utilities

```css
.border           /* All sides */
.border-top       /* Top border */
.border-right     /* Right border */
.border-bottom    /* Bottom border */
.border-left      /* Left border */
.border-0         /* Remove borders */
```

### Display & Position

**Display:**
```css
.d-none
.d-block
.d-inline
.d-inline-block
.d-flex
```

**Position:**
```css
.position-static
.position-relative
.position-absolute
.position-fixed
.position-sticky
```

### Width & Height

**Width:**
```css
.w-25     /* 25% */
.w-50     /* 50% */
.w-75     /* 75% */
.w-100    /* 100% */
.w-auto   /* auto */
```

**Height:**
```css
.h-25     /* 25% */
.h-50     /* 50% */
.h-75     /* 75% */
.h-100    /* 100% */
.h-auto   /* auto */
```

### Grid System Classes

**Container:**
```css
.container          /* Fixed-width (max-width: 1200px) */
.container-fluid    /* Full-width */
```

**Row:**
```css
.row                /* Standard row */
.row-gap-sm         /* Small gap */
.row-gap-md         /* Medium gap */
.row-gap-lg         /* Large gap */
.row-gap-xl         /* Extra large gap */
.row-no-gutters     /* No gutters */
```

**Column:**
```css
.col                /* Auto-width */
.col-1 to .col-12   /* Fixed-width columns */

/* Breakpoint-specific */
.col-xs-{n}         /* Extra small (<576px) */
.col-sm-{n}         /* Small (≥576px) */
.col-md-{n}         /* Medium (≥768px) */
.col-lg-{n}         /* Large (≥992px) */
.col-xl-{n}         /* Extra large (≥1200px) */
```

### CSS Variables

**Colors:**
```css
--color-bg-primary: #1a1a1a
--color-bg-secondary: #242424
--color-bg-tertiary: #2a2a2a
--color-text-primary: #e0e0e0
--color-text-secondary: #a0a0a0
--color-text-tertiary: #808080
--color-border-primary: #404040
--color-border-secondary: #505050
--color-accent-blue: #4a9eff
--color-accent-green: #4ade80
--color-accent-orange: #fb923c
--color-accent-red: #f87171
--color-accent-purple: #a78bfa
--color-accent-yellow: #fbbf24
```

**Spacing:**
```css
--spacing-xs: 0.25rem (4px)
--spacing-sm: 0.5rem (8px)
--spacing-md: 1rem (16px)
--spacing-lg: 1.5rem (24px)
--spacing-xl: 2rem (32px)
--spacing-2xl: 3rem (48px)
--spacing-3xl: 4rem (64px)
```

**Typography:**
```css
--font-size-xs: 0.75rem (12px)
--font-size-sm: 0.875rem (14px)
--font-size-base: 1rem (16px)
--font-size-lg: 1.125rem (18px)
--font-size-xl: 1.25rem (20px)
--font-size-2xl: 1.5rem (24px)
--font-size-3xl: 1.875rem (30px)
--font-size-4xl: 2.25rem (36px)
```

**Usage Example:**
```razor
<div class="p-lg mb-md bg-secondary border text-center">
    <h3 class="text-xl text-bold text-blue">Title</h3>
    <p class="text-sm text-secondary">Description text</p>
</div>
```

---

## Icon Components

### WfIcon

**Purpose**: Scalable vector icon component with 400+ icons across 23 categories, supporting customizable size and color.

**Parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Category` | `IconCategory` | Interface | Icon category |
| `Name` | `string` | "Home" | Icon name within the category |
| `Color` | `string?` | null | Icon color (CSS color value or variable) |
| `Size` | `int` | 24 | Icon size in pixels |
| `Weight` | `IconWeight` | Regular | Icon weight (reserved for future use) |
| `CustomClass` | `string?` | null | Additional CSS classes |
| `AdditionalAttributes` | `Dictionary<string, object>?` | null | Additional HTML attributes |

**IconCategory Enum:**
- `Interface` - Navigation and UI controls (home, menu, close, expand, etc.)
- `Actions` - CRUD operations (add, edit, delete, save, etc.)
- `Content` - Text editing (bold, italic, align, list, etc.)
- `Communication` - Messaging and social (chat, mail, phone, share, etc.)
- `Media` - Playback controls (play, pause, volume, camera, etc.)
- `System` - Status and notifications (info, success, error, warning, etc.)
- `Security` - Authentication and privacy (lock, shield, key, fingerprint, etc.)
- `Users` - People and profiles (user, group, team, avatar, etc.)
- `Commerce` - Shopping and finance (cart, wallet, invoice, receipt, etc.)
- `Time` - Calendar and scheduling (calendar, clock, timer, deadline, etc.)
- `Files` - File management and types (folder, file-pdf, file-doc, etc.)
- `Data` - Charts and analytics (chart-line, chart-pie, database, etc.)
- `Devices` - Hardware and connectivity (laptop, phone, wifi, cloud, etc.)
- `Development` - Dev tools (code, terminal, git-branch, docker, etc.)
- `Admin` - System administration (settings, logs, backup, permissions, etc.)
- `Weather` - Environmental conditions (sun, rain, cloud, temperature, etc.)
- `Travel` - Transportation and location (map, car, plane, compass, etc.)
- `Health` - Medical and wellness (heart, hospital, pill, stethoscope, etc.)
- `Food` - Culinary and dining (restaurant, coffee, pizza, burger, etc.)
- `Sports` - Athletics and fitness (trophy, dumbbell, running, football, etc.)
- `Education` - Learning and research (book, graduation-cap, microscope, etc.)
- `Legal` - Documents and compliance (document, contract, gavel, scales, etc.)
- `Brands` - Social and tech logos (brand-github, brand-google, etc.)

**IconWeight Enum:**
- `Thin` - Thin stroke weight (reserved for future use)
- `Light` - Light stroke weight (reserved for future use)
- `Regular` - Default stroke weight (2px)
- `Bold` - Bold stroke weight (reserved for future use)

**Usage:**

```razor
<!-- Basic icon -->
<WfIcon Category="WfIcon.IconCategory.Interface" Name="Home" />

<!-- Colored icon with custom size -->
<WfIcon Category="WfIcon.IconCategory.Actions" 
        Name="Edit" 
        Color="var(--color-accent-blue)" 
        Size="32" />

<!-- Using CSS variable colors -->
<WfIcon Category="WfIcon.IconCategory.System" 
        Name="Success" 
        Color="var(--color-accent-green)" />

<WfIcon Category="WfIcon.IconCategory.System" 
        Name="Error" 
        Color="var(--color-accent-red)" />

<!-- Icon in button -->
<WfButton Variant="WfButton.ButtonVariant.Primary">
    <WfIcon Category="WfIcon.IconCategory.Actions" 
            Name="Save" 
            Size="20" 
            Color="currentColor" />
    Save Changes
</WfButton>

<!-- Icon with custom class -->
<WfIcon Category="WfIcon.IconCategory.Communication" 
        Name="Mail" 
        CustomClass="notification-icon" />

<!-- Common category examples -->
<WfIcon Category="WfIcon.IconCategory.Interface" Name="Dashboard" />
<WfIcon Category="WfIcon.IconCategory.Actions" Name="Download" />
<WfIcon Category="WfIcon.IconCategory.Content" Name="Bold" />
<WfIcon Category="WfIcon.IconCategory.Communication" Name="Send" />
<WfIcon Category="WfIcon.IconCategory.Media" Name="Play" />
<WfIcon Category="WfIcon.IconCategory.Security" Name="Lock" />
<WfIcon Category="WfIcon.IconCategory.Users" Name="UserCircle" />
<WfIcon Category="WfIcon.IconCategory.Commerce" Name="Cart" />
<WfIcon Category="WfIcon.IconCategory.Time" Name="Calendar" />
<WfIcon Category="WfIcon.IconCategory.Files" Name="Folder" />
<WfIcon Category="WfIcon.IconCategory.Data" Name="ChartLine" />
<WfIcon Category="WfIcon.IconCategory.Devices" Name="Laptop" />
<WfIcon Category="WfIcon.IconCategory.Development" Name="Code" />
<WfIcon Category="WfIcon.IconCategory.Admin" Name="Settings" />
<WfIcon Category="WfIcon.IconCategory.Weather" Name="Sun" />
<WfIcon Category="WfIcon.IconCategory.Travel" Name="MapPin" />
<WfIcon Category="WfIcon.IconCategory.Health" Name="Heart" />
<WfIcon Category="WfIcon.IconCategory.Food" Name="Restaurant" />
<WfIcon Category="WfIcon.IconCategory.Sports" Name="Trophy" />
<WfIcon Category="WfIcon.IconCategory.Education" Name="Book" />
<WfIcon Category="WfIcon.IconCategory.Legal" Name="Gavel" />
<WfIcon Category="WfIcon.IconCategory.Brands" Name="BrandGithub" />

<!-- Inline styling -->
<div style="display: flex; align-items: center; gap: 0.5rem;">
    <WfIcon Category="WfIcon.IconCategory.System" 
            Name="CheckCircle" 
            Color="var(--color-accent-green)" />
    <span>Task completed successfully</span>
</div>

<!-- Navigation with icons -->
<WfNavbar>
    <WfNavLink Href="/">
        <WfIcon Category="WfIcon.IconCategory.Interface" Name="Home" Size="20" />
        Home
    </WfNavLink>
    <WfNavLink Href="/settings">
        <WfIcon Category="WfIcon.IconCategory.Admin" Name="Settings" Size="20" />
        Settings
    </WfNavLink>
</WfNavbar>
```

**Common Icon Names by Category:**

**Interface:** Home, Menu, Sidebar, Back, Forward, Close, Refresh, Expand, Collapse, CaretDown, Dashboard, GridView, ListView

**Actions:** Add, Edit, Trash, Save, Download, Upload, Copy, Paste, Archive, Pin, Favorite

**Content:** Bold, Italic, Underline, AlignLeft, AlignCenter, AlignRight, OrderedList, UnorderedList, Link, Image

**Communication:** Chat, Message, Mail, Phone, VideoCall, Share, Reply, Forward

**Media:** Play, Pause, Stop, VolumeHigh, Camera, Gallery, Video

**System:** Info, Success, Error, Warning, Bell, NotificationDot

**Security:** Lock, Unlock, Shield, Eye, EyeOff, Fingerprint

**Users:** User, UserCircle, UserAdd, Users, Group, Team, Profile

**Commerce:** Cart, Store, Tag, Wallet, CreditCard, Invoice, Receipt

**Time:** Calendar, Clock, Timer, Stopwatch, Schedule, Reminder

**Files:** File, Folder, FolderOpen, FilePdf, FileDoc, FileImage

**Data:** ChartLine, ChartPie, ChartBar, Database, TrendUp, Metrics

**Devices:** Computer, Laptop, Phone, Cloud, Wifi, Network

**Development:** Code, Terminal, GitBranch, Docker, Api, Deploy

**Note:** For a complete list of all 400+ available icons, use the IconShowcase component or refer to the IconSpec documentation.

**Direct Static Usage:**

For advanced scenarios, icons can be accessed directly from the static classes:

```csharp
// Get SVG markup directly
string iconSvg = WfIcons.Interface.Home("#4a9eff", 32);
string downloadIcon = WfIcons.Actions.Download("var(--color-accent-blue)", 24);

// Use in MarkupString
@((MarkupString)WfIcons.System.Success("var(--color-accent-green)", 20))
```

**Design Features:**
- **Flat Design**: Clean 2px stroke SVG icons with no fills or shadows
- **Scalable**: Vector-based icons scale perfectly at any size
- **Customizable**: Full color and size control via parameters
- **Consistent**: All icons follow the same 24x24 base viewBox
- **Lightweight**: Pure SVG markup with no dependencies
- **Accessible**: Semantic naming and proper markup structure
- **Performance**: Static class generation for optimal rendering

**CSS Styling:**

Icons inherit color from their parent unless explicitly set:

```css
/* Icon inherits text color */
.button-primary .wf-icon {
    color: inherit;
}

/* Custom icon styling */
.notification-icon {
    animation: pulse 2s infinite;
}

@keyframes pulse {
    0%, 100% { opacity: 1; }
    50% { opacity: 0.5; }
}
```

**Best Practices:**

1. **Use appropriate sizes**: 16px (small), 20px (button), 24px (default), 32px (large), 48px (hero)
2. **Leverage CSS variables**: Use `var(--color-accent-blue)` for consistent theming
3. **Set `currentColor`**: For icons that should match parent text color
4. **Align with text**: Icons are vertically centered by default
5. **Consider accessibility**: Pair with descriptive text or aria-labels
6. **Optimize performance**: Use direct static methods for repeated icons

---

## Best Practices

### 1. Use the Grid System

Always use `WfContainer`, `WfRow`, and `WfColumn` for responsive layouts:

```razor
<WfContainer>
    <WfRow Gap="WfRow.GapSize.Large">
        <WfColumn Md="8">
            <!-- Main content -->
        </WfColumn>
        <WfColumn Md="4">
            <!-- Sidebar -->
        </WfColumn>
    </WfRow>
</WfContainer>
```

### 2. Leverage Two-Way Binding

Use `@bind-` directives for form components:

```razor
<WfInput @bind-Value="email" />
<WfCheckbox @bind-Checked="agreed" />
<WfSelect @bind-Value="country" TValue="string" />
```

### 3. Implement Form Validation

Use validation states for better UX:

```razor
<WfInput Label="Email" 
         @bind-Value="email"
         State="@(IsValidEmail(email) ? WfInput.ValidationState.Valid : WfInput.ValidationState.Invalid)"
         ErrorMessage="Please enter a valid email" />
```

### 4. Use Event Callbacks

Handle user interactions with event callbacks:

```razor
<WfButton OnClick="HandleSave">Save</WfButton>
<WfDropdownItem OnClick="HandleDelete">Delete</WfDropdownItem>
<WfModal IsVisibleChanged="OnModalToggle" />
```

### 5. Choose Appropriate Components

- **Cards**: Group related content
- **Alerts**: Temporary feedback messages
- **Modals**: Focus attention on important actions
- **Toasts**: Non-blocking notifications
- **Dialogs**: Confirmation prompts

### 6. Maintain Consistent Spacing

Use the gap system and spacing utilities:

```razor
<WfRow Gap="WfRow.GapSize.Medium">
    <!-- Columns with consistent spacing -->
</WfRow>

<div class="p-lg mb-md">
    <!-- Content with padding and margin -->
</div>
```

### 7. Optimize for Mobile

Test on mobile devices and use responsive column spans:

```razor
<WfRow>
    <WfColumn Xs="12" Md="6" Lg="4">
        <!-- Responsive column -->
    </WfColumn>
</WfRow>
```

### 8. Use Utility Classes

Leverage utility classes for rapid styling:

```razor
<div class="p-md mb-lg text-center">
    <h3 class="text-xl text-bold text-primary">Title</h3>
</div>
```

### 9. Follow Component Patterns

Use cascading components correctly:

```razor
<!-- Tabs with TabItems -->
<WfTabs>
    <WfTabItem Title="Tab 1">Content</WfTabItem>
</WfTabs>

<!-- Carousel with CarouselItems -->
<WfCarousel>
    <WfCarouselItem>Slide</WfCarouselItem>
</WfCarousel>

<!-- Accordion with AccordionItems -->
<WfAccordion>
    <WfAccordionItem Title="Section">Content</WfAccordionItem>
</WfAccordion>
```

### 10. Inject Services Properly

For service-based components:

```razor
@inject ToastService ToastService
@inject DialogService DialogService

<!-- Add components to layout -->
<WfToast />
<WfDialog />
```

---

## Theming & Customization

### CSS Variable Customization

Override CSS variables to customize the theme:

```css
/* custom-theme.css */
:root {
    /* Custom colors */
    --color-bg-primary: #0a0e27;
    --color-bg-secondary: #141937;
    --color-accent-blue: #00d4ff;
    --color-accent-green: #00ff88;
    
    /* Custom spacing */
    --spacing-md: 1.25rem;
    --spacing-lg: 2rem;
}
```

Include after WireFrameUI CSS:

```html
<link href="_content/WireFrame.UI/css/wireframe/bundle.css" rel="stylesheet" />
<link href="css/custom-theme.css" rel="stylesheet" />
```

### Component Customization

Use `AdditionalAttributes` for custom styling:

```razor
<!-- Custom classes -->
<WfCard class="my-custom-card elevated-card">
    Content
</WfCard>

<!-- Custom styles -->
<WfButton style="border-radius: 20px; padding: 1rem 2rem;">
    Custom Button
</WfButton>

<!-- Data attributes -->
<WfInput data-test-id="email-input" 
         data-analytics="user-email" />
```

### Creating Custom Components

Extend WireFrameUI components:

```razor
@* CustomCard.razor *@
@inherits WfCard

<WfCard Accent="true" 
        AccentColorType="WfCard.AccentColor.Primary"
        @attributes="AdditionalAttributes">
    <div class="custom-card-content">
        @ChildContent
    </div>
</WfCard>

@code {
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
```

---

## Component Summary

**Total Components: 46**

### Layout (3)
- WfContainer, WfRow, WfColumn

### Buttons (2)
- WfButton, WfButtonGroup

### Forms (8)
- WfInput, WfTextarea, WfSelect, WfCheckbox, WfRadio, WfSwitch, WfRange, WfInputGroup

### Rich Content (1)
- WfRichTextEditor

### Display (4)
- WfCard, WfAlert, WfBadge, WfTable, WfSkeleton

### Charts (3)
- WfPieChart, WfBarChart, WfDoughnutChart

### Navigation (11)
- WfNavbar, WfNavLink, WfBreadcrumb, WfBreadcrumbItem, WfPagination, WfDropdown, WfDropdownItem, WfTabs, WfTabItem, WfAccordion, WfAccordionItem

### Picker Components (4)
- WfDatePicker, WfTimePicker, WfColorPicker, WfFileUpload

### Overlays (3)
- WfModal, WfToast, WfDialog

### Progress (2)
- WfProgress, WfSpinner

### Media (6)
- WfCarousel, WfCarouselItem, WfThumbnail, WfThumbnailGrid, WfThumbnailList, WfThumbnailListItem

### Utilities (2)
- WfDivider, WfLink

---

## Requirements

**Framework:**
- .NET 9 SDK or later
- Blazor WebAssembly
- C# 12 or later

**Dependencies:**
- None - Pure C# and CSS
- No JavaScript libraries required (except minimal JS for RichTextEditor execCommand)

**Browser Support:**
- Modern browsers (Chrome, Firefox, Safari, Edge)
- Mobile browsers (iOS Safari, Chrome Mobile)

---

## Package Information

**Package Name:** WireFrame.UI  
**Version:** 2.0  
**Author:** WireFrameUI Team  
**License:** MIT  

**Features:**
- 46 production-ready components
- Responsive grid system
- Form components with validation
- Data visualization charts
- Service-based dialogs and toasts
- Mobile-first design
- Zero external dependencies

---

## Support

For issues, feature requests, or contributions:
- GitHub: [WireFrameUI Repository]
- Documentation: [WireFrameUI Docs]
- NuGet: https://www.nuget.org/packages/WireFrame.UI

---

**Last Updated:** November 2024  
**Documentation Version:** 2.0  
**Compatible With:** .NET 9 Blazor WASM