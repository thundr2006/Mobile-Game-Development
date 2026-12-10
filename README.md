# Mobile-Game-Development

### Installation:
Download zip of project.
Build game for an iOS Mobile and use a Mac device to install the device.

### Menu Navigation
- Play Arrow Button to play 
- Cog Button for Settings
- X Button to Close Menu

### Game Controls
- On-Screen Joystick / Gyroscope to steer
  * (Gyroscope will have to be enabled in settings)
- Press or Hold Circle button to shoot
- Tab Swap button to swap player attacks.

## Testing:

|Device|Test|Expected|Outcome|Changes|
|-|-|-|-|-|
|iPhone 13 Pro|Pausing on Focus Lost|Pause Menu is opened when the focus is lost on the app.|Works as expected. No change required.||
|iPhone 13 Pro|Data is saved|Data is saved on opening and closing. Data is also saved on next level. So only save the levels that are cleared.|Works as expected. No change required, however settings menu should be further expanded for more settings. That’s a feature request not a test.||
|iPhone 13 Pro|Swapping attacks work|Pressing the swap button spins the button and changes the attack type.|__**Almost Works as expected**__, however the spinning effect does not work when you are on the 3rd attack changing to the 1st since it only spins if changing from odd to even and even to odd because of modulo.|**Resolved**. Fixed the swap rotation visual bug.|
|iPhone 13 Pro|FOV changes|Changing FOV in settings works.|Works as expected. Should be clamped, and changed to a slider. Will in be next major test.||
|iPhone 13 Pro|Gyroscopic controls work|Tilting the phone with gyroscopic setting on, moves and rotates the player ship.|**Gyroscope does not update after changing in settings during gameplay.**|**Resolved**. Cause of issue was not enabling device on update in settings.|
|iPhone 13 Pro|Pausing freezes the game state|Pausing should freeze the enemy ships and projectiles, and everything else.|**Pausing does not freeze enemy movement**, however everything else pauses. Animations should also be paused ideally.|**Resolved**. Cause of issue was enemies colliding and knocking themselves towards the camera during pausing, making it appear as if they were un-paused.|
|iPhone 13 Pro|Stage clearing|Clearing all enemies from the stage, should progress to the next stage or titlescreen.|**Clearing all enemies does not progress to the next stage or the titlescreen. Look into this.**|**Resolved**. Cause of issue was enemies not being removed from the list when being destroyed fixed, by doing OnDestroy.|
|iPhone 13 Pro|Enemy spawning |Enemy spawning should be random across the spawn plane.|**Floater enemies are spawning randomly in columns, this is not the randomness expected.**|**Resolved**. Cause of issue using integers instead of floats in Random.Range(), adding f to the integers tells Unity to treat them as a random float range.|

**Things to be added or improved:**
-	More planned enemy types
-	Settings needs a visual work
-	Main menu needs a visual work
-	Make the levels feel more like a level
-	Add the remaining few enemies from the concepts
-	Make settings a slider
-	Do accessibility features and put them in the settings. Lol.


## References:
None as of yet, so heres the template.
`[NAME OF ASSET] by [NAME OR USERNAME]: <LINK>`

