# Prototype for Evaluating the EUD4XR Approach

## Prerequisites

The prototype relies on two external services that must be running before launch:

- **Intelligent Conversational Agent (ICA)** — the chatbot server, available at [EUD4XR/ica](https://github.com/EUD4XR/ica).
- **Custom Home Assistant component** developed within EUD4XR, which acts as the XR Rule Engine.

## Configuration

### 1. ICA

In the ICA repository, open `secrets.js` and set:

- the Home Assistant server URL;
- a Home Assistant long-lived access token (see the [official authentication docs](https://www.home-assistant.io/docs/authentication/) for how to generate one).

### 2. Unity client

In `DualChatbotServerSettings.cs`, replace `URL_SERVER_1` (or `URL_SERVER_2`) with the URL of the machine running the ICA.

### 3. OpenCV for Unity

Buy, download and import the [OpenCV for Unity](https://assetstore.unity.com/packages/tools/integration/opencv-for-unity-21088) plugin by Enox Software from the Unity Asset Store.

### 4. Voice recognition (Picovoice)

Wake-word detection and intent parsing are handled by [Picovoice](https://picovoice.ai/). To enable it:

1. Install the Picovoice Unity plugin.
2. Create a Picovoice account and generate an access token.
3. Paste the token into `Secrets.cs`.
4. From the Picovoice console, generate a wake-word file (see the [official guide](https://picovoice.ai/blog/complete-guide-to-wake-word/)) and copy it into `StreamingAssets/Picovoice/`.

The repository already contains `porcupine` and `rhino` resource files for Italian. Files for other supported languages can be downloaded here:

- [porcupine](https://github.com/Picovoice/porcupine/tree/master/lib/common)
- [rhino](https://github.com/Picovoice/rhino/tree/master/lib/common)

### 5. Set Interaction Buttons

For debugging and testing purposes, you can configure shortcuts to start the chatbot interaction from either the keyboard or the headset controller.

In our setup, we used the `Space` key on the keyboard and the `leftGrip` button on the controller as testing shortcuts, replacing the wake-up word during development.
To configure these buttons, follow these steps.

1. From the `Edit` menu, select `Project Settings`.

2. Select `Input System Package`.

   If the Input Actions are already configured, you should see a view similar to [Figure 1](#figure-1).

<a id="figure-1"></a>
<p align="center">
  <img src="Readme-images/input-actions_img1.png" alt="Default configured Input Actions" width="850"/>
</p>
<p align="center">
  <em>Figure 1. Input Actions already configured in the Input System Package settings.</em>
</p>

3. If the Input Actions are not configured, you will see a view similar to [Figure 2](#figure-2). In this case, select `Create and assign a default project-wide Action Asset`.

<a id="figure-2"></a>
<p align="center">
  <img src="Readme-images/input-actions_img2.png" alt="Not configured Input Actions" width="850"/>
</p>
<p align="center">
  <em>Figure 2. Input Actions not configured yet. Unity allows creating and assigning a default project-wide Action Asset.</em>
</p>

4. Create a new Action Map, for example `eud4xr`, as shown in [Figure 3](#figure-3).

<a id="figure-3"></a>
<p align="center">
  <img src="Readme-images/input-actions_img3.png" alt="Create a new Action Map" width="850"/>
</p>
<p align="center">
  <em>Figure 3. Creation of a new Action Map named eud4xr.</em>
</p>

5. In the `Actions` section, create a new action and add a binding to it, as shown in [Figure 4](#figure-4).

<a id="figure-4"></a>
<p align="center">
  <img src="Readme-images/input-actions_img4.png" alt="Add a new binding" width="850"/>
</p>
<p align="center">
  <em>Figure 4. Adding a new binding to the created action.</em>
</p>

6. When selecting the binding type, `Add Binding` is usually sufficient, as shown in [Figure 5](#figure-5).

<a id="figure-5"></a>
<p align="center">
  <img src="Readme-images/input-actions_img5.png" alt="Available binding types" width="850"/>
</p>
<p align="center">
  <em>Figure 5. Available binding types. In most cases, Add Binding is enough.</em>
</p>

7. Select the desired controller input. For example, [Figure 6](#figure-6) shows the available bindings for the XR `leftController`.

<a id="figure-6"></a>
<p align="center">
  <img src="Readme-images/input-actions_img6.png" alt="XR leftController bindings" width="850"/>
</p>
<p align="center">
  <em>Figure 6. Available bindings for the XR leftController.</em>
</p>

8. Finally, assign the created Input Action to the `Interaction Button` property of the `ChatbotManager` script, as shown in [Figure 7](#figure-7).

<a id="figure-7"></a>
<p align="center">
  <img src="Readme-images/input-actions_img7.png" alt="Assign Input Action to ChatbotManager" width="850"/>
</p>
<p align="center">
  <em>Figure 7. Assignment of the created Input Action to the Interaction Button property of the ChatbotManager script.</em>
</p>

## Build and run

1. Build the project for Android from Unity.
2. Install the resulting APK on your Meta headset.

## Usage

To start a conversation with the chatbot, either:

- press the **side trigger** on the left controller, or
- say the wake word **"Hey Bot"**.