# Desktop mate: planned animations

Catalog of the animations planned for the desktop mate (Godot, VRM model). Clip names match the Spanish version; this file has the current priorities.

## Production

- All animations will be made in Blender, **except the dances** (clips starting with `dance_`) and the entries marked **(by code)**.
- Entries marked **(by code)** are handled in Godot in real time, because they depend on the cursor, dragging or physics, move only a few bones on top of any pose, or use the facial expressions of the VRM model. Do not create Blender clips for them.
- A face that the model has no expression for is made by mixing the existing ones, or by adding that expression to the model.
- An animation on this list is planned; that does not mean it already exists.

## Priorities

| Priority | Meaning | Entries |
| --- | --- | --- |
| P0 | Initial clips, the minimum for it to work | 17 |
| P1 | Essential for it to feel alive | 90 |
| P2 | Adds variety and naturalness | 119 |
| P3 | Extra, done last | 51 |

## The 17 initial clips (P0)

These are made first.

| No. | Clip | Animation |
| --- | --- | --- |
| 1 | `idle_neutral` | Neutral |
| 2 | `idle_look_around` | Look around |
| 3 | `idle_stretch` | Stretch |
| 4 | `walk_normal` | Normal walk |
| 5 | `turn_180` | 180° turn in place |
| 6 | `sit_down_edge` | Sit down on the edge |
| 7 | `sit_edge_idle` | Legs hanging, still |
| 8 | `stand_up_edge` | Stand up from the edge |
| 9 | `fall_free` | Free fall |
| 10 | `land_soft` | Soft landing |
| 11 | `dance_medium_01` | Medium dance, first variant |
| 12 | `jump_anticipation` | Jump anticipation |
| 13 | `jump_takeoff` | Takeoff |
| 14 | `jump_rise` | Rise |
| 15 | `hang_ledge` | Hang from the edge |
| 16 | `hang_climb_up` | Climb up from the edge |
| 17 | `emote_stomp` | Stomp |

## Full catalog

### 1. Base layer (always active)

| Clip | Animation | Priority |
| --- | --- | --- |
| `base_breathing` | Breathing **(by code)** | P1 |
| `base_blink` | Normal blink **(by code)** | P1 |
| `base_blink_double` | Double blink **(by code)** | P2 |
| `base_blink_slow` | Slow blink **(by code)** | P2 |
| `base_eye_micro` | Eye micro-movements **(by code)** | P1 |
| `base_look_at_cursor` | Look at the cursor: eyes, then head, then torso **(by code)** | P1 |
| `base_body_sway` | Slight body sway **(by code)** | P2 |
| `base_hair_cloth` | Hair and clothing motion **(by code)** | P1 |
| `hand_relaxed` | Relaxed hand | P1 |
| `hand_fist` | Fist | P2 |
| `hand_point` | Pointing hand | P2 |
| `hand_grab` | Grabbing hand | P1 |

### 2. Standing idle: poses

| Clip | Animation | Priority |
| --- | --- | --- |
| `idle_neutral` | Neutral | P0 |
| `idle_neutral_variants` | Neutral variants (1 or 2 more) | P1 |
| `idle_weight_left` | Weight on left leg | P1 |
| `idle_weight_right` | Weight on right leg | P1 |
| `idle_hands_behind` | Hands behind back | P2 |
| `idle_hands_hips` | Hands on hips | P2 |
| `idle_arms_crossed` | Arms crossed | P2 |
| `idle_transitions` | Transitions between poses **(by code)** | P1 |

### 3. Standing idle: occasional gestures

| Clip | Animation | Priority |
| --- | --- | --- |
| `idle_look_around` | Look around | P0 |
| `idle_look_up` | Look up **(by code)** | P2 |
| `idle_look_down` | Look down **(by code)** | P2 |
| `idle_stretch` | Stretch | P0 |
| `idle_roll_shoulders` | Roll shoulders | P2 |
| `idle_roll_neck` | Roll neck | P2 |
| `idle_yawn` | Yawn | P1 |
| `idle_sigh` | Sigh | P2 |
| `idle_sneeze` | Sneeze | P2 |
| `idle_fix_hair` | Fix hair | P1 |
| `idle_fix_clothes` | Adjust clothes | P2 |
| `idle_scratch_head` | Scratch head | P2 |
| `idle_scratch_cheek` | Scratch cheek | P3 |
| `idle_check_nails` | Check nails | P3 |
| `idle_check_time` | Check the time | P2 |
| `idle_tap_foot` | Tap foot | P2 |
| `idle_rock_heels` | Rock on heels | P2 |
| `idle_hum` | Hum | P3 |
| `idle_kick_pebble` | Kick an imaginary pebble | P3 |
| `idle_think_chin` | Think with hand on chin | P2 |

### 4. Locomotion

| Clip | Animation | Priority |
| --- | --- | --- |
| `walk_normal` | Normal walk | P0 |
| `walk_slow` | Slow walk | P2 |
| `walk_happy` | Happy walk | P2 |
| `walk_tired` | Tired walk | P2 |
| `walk_tiptoe` | Tiptoe walk | P3 |
| `jog` | Jog | P2 |
| `run` | Run | P1 |
| `walk_start` | Walk start | P1 |
| `walk_stop` | Walk stop | P1 |
| `run_start` | Run start | P2 |
| `run_stop` | Run stop | P2 |
| `turn_45` | 45° turn in place | P2 |
| `turn_90` | 90° turn in place | P1 |
| `turn_180` | 180° turn in place | P0 |
| `walk_turn_180` | 180° turn while walking | P1 |
| `walk_side` | Side steps | P2 |
| `walk_backward` | Walk backward | P2 |
| `stumble_recover` | Stumble and recover | P2 |
| `ledge_peek_stop` | Peek over the edge and stop | P1 |
| `balance_narrow` | Balance on narrow surfaces | P3 |

### 5. Jumps and falls

| Clip | Animation | Priority |
| --- | --- | --- |
| `jump_anticipation` | Jump anticipation | P0 |
| `jump_takeoff` | Takeoff | P0 |
| `jump_rise` | Rise | P0 |
| `jump_apex` | Apex | P1 |
| `jump_descend` | Descent | P1 |
| `jump_window_short` | Short jump between windows | P1 |
| `jump_window_long` | Long jump between windows | P2 |
| `fall_free` | Free fall | P0 |
| `fall_panic` | Panicked fall | P2 |
| `land_soft` | Soft landing | P0 |
| `land_hard` | Hard landing | P1 |
| `land_roll` | Rolling landing | P2 |
| `land_on_butt` | Landing on the butt | P1 |
| `get_up_face_up` | Get up from lying face up | P1 |
| `get_up_face_down` | Get up from lying face down | P1 |
| `dust_off` | Dust off | P2 |

### 6. Climbing and edges

| Clip | Animation | Priority |
| --- | --- | --- |
| `hang_ledge` | Hang from the edge | P0 |
| `hang_shimmy` | Move sideways while hanging | P3 |
| `hang_climb_up` | Climb up from the edge | P0 |
| `hang_let_go` | Let go of the edge | P1 |
| `climb_up_side` | Climb up the side | P2 |
| `climb_down_side` | Climb down the side | P3 |
| `slide_down_side` | Slide down the side | P3 |
| `screen_enter` | Enter the screen | P1 |
| `screen_exit` | Exit the screen | P1 |
| `screen_peek` | Peek from a screen edge | P2 |

### 7. Sitting: getting in and out

| Clip | Animation | Priority |
| --- | --- | --- |
| `sit_down_edge` | Sit down on the edge | P0 |
| `sit_down_floor` | Sit down on the floor | P1 |
| `stand_up_edge` | Stand up from the edge | P0 |
| `stand_up_floor` | Stand up from the floor | P1 |
| `sit_jump_off_edge` | Jump off the edge from sitting | P1 |

### 8. Sitting: poses

| Clip | Animation | Priority |
| --- | --- | --- |
| `sit_edge_idle` | Legs hanging, still | P0 |
| `sit_edge_swing_legs` | Legs hanging, swinging | P1 |
| `sit_legs_crossed` | Legs crossed | P1 |
| `sit_lean_back` | Leaning back on hands | P2 |
| `sit_hug_knees` | Hugging knees | P2 |
| `sit_chin_hands` | Chin resting on hands | P2 |
| `sit_sideways` | Sideways | P3 |
| `sit_kneeling` | Kneeling | P3 |
| `sit_lotus` | Lotus position | P3 |

### 9. Sitting: gestures

| Clip | Animation | Priority |
| --- | --- | --- |
| `sit_shift_pose` | Shift pose | P1 |
| `sit_look_down` | Look down **(by code)** | P1 |
| `sit_look_sides` | Look to the sides **(by code)** | P1 |
| `sit_stretch` | Stretch | P2 |
| `sit_yawn` | Yawn | P2 |
| `sit_wave` | Wave | P2 |
| `sit_nod_off` | Nod off | P2 |
| `sit_clap` | Clap | P3 |
| `sit_music_sway` | Sway to the music | P1 |
| `sit_hold_on` | Hold on when the window moves | P1 |
| `sit_lose_balance_recover` | Lose balance and recover | P2 |
| `sit_lose_balance_fall` | Lose balance and fall | P2 |

### 10. Lying down and sleeping

| Clip | Animation | Priority |
| --- | --- | --- |
| `lie_down` | Lie down | P1 |
| `lie_get_up` | Get up from lying down | P1 |
| `lie_back` | On the back | P2 |
| `lie_belly` | On the belly | P2 |
| `lie_side` | On the side | P2 |
| `lie_belly_kick_feet` | On the belly, kicking feet | P2 |
| `sleep_rub_eyes` | Rub eyes | P2 |
| `sleep_fall_asleep` | Fall asleep | P1 |
| `sleep_sitting` | Sleep sitting | P1 |
| `sleep_standing` | Sleep standing | P3 |
| `sleep_lying` | Sleep lying down | P1 |
| `sleep_turn_over` | Turn over while asleep | P2 |
| `sleep_talk` | Sleep talk | P3 |
| `wake_calm` | Wake up calmly | P1 |
| `wake_startled` | Wake up startled | P2 |
| `wake_grumpy` | Wake up grumpy | P3 |

### 11. Mouse: dragging

| Clip | Animation | Priority |
| --- | --- | --- |
| `drag_pick_up` | Get picked up | P1 |
| `drag_hang` | Hang while being dragged | P1 |
| `drag_swing` | Swing according to speed **(by code)** | P1 |
| `drag_kick` | Kick and struggle | P2 |
| `drag_dizzy` | Get dizzy when shaken | P2 |
| `drag_release_soft` | Gentle release | P1 |
| `drag_thrown` | Get thrown | P2 |

### 12. Mouse: touching

| Clip | Animation | Priority |
| --- | --- | --- |
| `pet_head_start` | Head pat: start | P1 |
| `pet_head_loop` | Head pat: sustained | P1 |
| `pet_head_end` | Head pat: end | P1 |
| `poke_cheek` | Cheek poke | P2 |
| `poke_shoulder` | Shoulder poke | P2 |
| `poke_arm` | Arm poke | P3 |
| `poke_belly` | Belly poke | P2 |
| `poke_foot` | Foot poke | P3 |
| `tickle` | Tickle | P2 |
| `annoyed_clicks` | Annoyed by too many clicks | P1 |
| `push_cursor_away` | Push the cursor away | P2 |
| `high_five` | High five | P2 |
| `handshake` | Handshake | P3 |
| `cursor_chase` | Chase the cursor | P2 |
| `cursor_catch` | Catch the cursor | P2 |
| `cursor_dodge` | Dodge the cursor | P3 |

### 13. Music

| Clip | Animation | Priority |
| --- | --- | --- |
| `music_notice` | Notice the music starting | P1 |
| `music_head_bob` | Bob head to the beat **(by code)** | P1 |
| `music_foot_tap` | Tap foot to the beat | P1 |
| `music_finger_snap` | Snap fingers | P2 |
| `music_clap` | Clap to the beat | P2 |
| `dance_medium_01` | Medium dance, first variant | P0 |
| `dance_medium_more` | Medium dance, 2 or more extra variants | P2 |
| `dance_soft` | Soft dance, 3 or more variants | P1 |
| `dance_energetic` | Energetic dance, 3 or more variants | P1 |
| `dance_slow` | Slow dance | P2 |
| `music_air_guitar` | Air guitar | P2 |
| `music_air_drums` | Air drums | P3 |
| `music_sing_mic` | Sing with a microphone | P2 |
| `music_headbang` | Headbang | P2 |
| `music_headphones_on` | Put headphones on | P3 |
| `music_headphones_off` | Take headphones off | P3 |
| `music_final_pose` | Final pose | P2 |
| `music_paused_wait` | Wait when the music pauses | P1 |
| `music_catch_breath` | Catch breath | P2 |

### 14. Emotions: face

| Clip | Animation | Priority |
| --- | --- | --- |
| `face_neutral` | Neutral **(by code)** | P1 |
| `face_happy` | Happy **(by code)** | P1 |
| `face_sad` | Sad **(by code)** | P1 |
| `face_angry` | Angry **(by code)** | P1 |
| `face_surprised` | Surprised **(by code)** | P1 |
| `face_scared` | Scared **(by code)** | P2 |
| `face_embarrassed` | Embarrassed **(by code)** | P2 |
| `face_confused` | Confused **(by code)** | P2 |
| `face_bored` | Bored **(by code)** | P2 |
| `face_proud` | Proud **(by code)** | P3 |
| `face_mischievous` | Mischievous **(by code)** | P3 |
| `face_sleepy` | Sleepy **(by code)** | P1 |
| `face_visemes` | Vowels A, I, U, E, O for speech **(by code)** | P2 |

### 15. Emotions: body

| Clip | Animation | Priority |
| --- | --- | --- |
| `emote_laugh_soft` | Soft laugh | P1 |
| `emote_laugh_hard` | Hard laugh | P2 |
| `emote_celebrate` | Celebrate | P1 |
| `emote_jump_joy` | Jump for joy | P2 |
| `emote_cry` | Cry | P2 |
| `emote_slump` | Slump in disappointment | P1 |
| `emote_angry` | Get angry | P1 |
| `emote_stomp` | Stomp | P0 |
| `emote_pout` | Pout with puffed cheeks | P2 |
| `emote_startled` | Get startled | P1 |
| `emote_tremble` | Tremble **(by code)** | P2 |
| `emote_hide` | Hide | P2 |
| `emote_cover_face` | Cover face | P2 |
| `emote_shrug` | Shrug | P1 |

### 16. Communication

| Clip | Animation | Priority |
| --- | --- | --- |
| `comm_wave_hello` | Wave hello | P1 |
| `comm_wave_goodbye` | Wave goodbye | P1 |
| `comm_bow` | Bow | P2 |
| `comm_nod_yes` | Nod yes **(by code)** | P1 |
| `comm_shake_no` | Shake head no **(by code)** | P1 |
| `comm_point` | Point in several directions | P1 |
| `comm_talk` | Talk with gestures, 3 to 5 variants | P1 |
| `comm_listen` | Listen | P2 |
| `comm_think` | Think | P2 |
| `comm_idea` | Have an idea | P2 |
| `comm_thumbs_up` | Thumbs up | P1 |
| `comm_heart` | Hand heart | P2 |
| `comm_blow_kiss` | Blow a kiss | P3 |
| `comm_wink` | Wink **(by code)** | P2 |
| `comm_shush` | Shush | P3 |
| `comm_get_attention` | Get the user's attention | P1 |
| `comm_tap_screen` | Tap on the "screen" | P2 |

### 17. System events

| Clip | Animation | Priority |
| --- | --- | --- |
| `sys_appear` | Appear on startup | P1 |
| `sys_shutdown_bye` | Say goodbye on shutdown | P1 |
| `sys_notif_arrive` | React to a notification | P1 |
| `sys_notif_read` | Read the notification | P2 |
| `sys_notif_show` | Show the notification | P2 |
| `sys_battery_low` | Low battery: exhausted | P1 |
| `sys_battery_charging` | Battery charging | P2 |
| `sys_battery_full` | Battery full | P2 |
| `sys_hot_fan` | High CPU or temperature: fan self | P2 |
| `sys_hot_sweat` | High CPU or temperature: sweat | P2 |
| `sys_weather_cold` | Very cold weather | P3 |
| `sys_weather_rain` | Rainy weather | P3 |
| `sys_net_lost` | Internet lost | P2 |
| `sys_net_restored` | Connection restored | P2 |
| `sys_error` | Error | P2 |
| `sys_task_done` | Task finished | P1 |
| `sys_download_carry` | Download: carry a box | P3 |
| `sys_screenshot_pose` | Screenshot: pose, 3 variants | P3 |
| `sys_volume_loud` | Very loud volume: cover ears | P2 |
| `sys_alarm` | Alarm | P2 |
| `sys_reminder` | Reminder | P2 |
| `sys_pomodoro_end` | End of pomodoro | P3 |
| `sys_focus_work` | Focus mode: work quietly | P2 |
| `sys_user_returns` | User returns after a while | P1 |

### 18. Windows

| Clip | Animation | Priority |
| --- | --- | --- |
| `win_open_surprise` | Window opens: surprise | P2 |
| `win_open_investigate` | Window opens: investigate | P2 |
| `win_closed_fall` | Its window closes: start falling | P1 |
| `win_move_adjust` | Window moves: adjust | P1 |
| `win_resize_adjust` | Window resizes: adjust | P2 |
| `win_push` | Push a window | P3 |
| `win_pull` | Pull a window | P3 |
| `win_lean` | Lean on a window | P2 |
| `win_peek_behind` | Peek from behind | P2 |
| `win_workspace_exit` | Workspace change: exit | P1 |
| `win_workspace_enter` | Workspace change: enter | P1 |
| `win_workspace_dragged` | Workspace change: get dragged along | P3 |
| `win_fullscreen_hide` | Fullscreen: hide | P1 |

### 19. Activities with props (each one: take out, use, put away)

| Clip | Animation | Priority |
| --- | --- | --- |
| `prop_read` | Read | P2 |
| `prop_write` | Write | P3 |
| `prop_draw` | Draw | P3 |
| `prop_laptop` | Use a laptop | P2 |
| `prop_phone` | Use a phone | P2 |
| `prop_console` | Play on a console | P2 |
| `prop_eat` | Eat | P2 |
| `prop_drink` | Drink coffee or tea | P2 |
| `prop_water_plant` | Water a plant | P3 |
| `prop_sweep` | Sweep | P3 |
| `prop_instrument` | Play an instrument | P3 |
| `prop_umbrella` | Use an umbrella | P3 |
| `prop_pillow_blanket` | Use a pillow and blanket | P3 |
| `prop_ball` | Play with a ball | P3 |
| `prop_bubbles` | Blow bubbles | P3 |
| `prop_exercise` | Exercise | P3 |
| `prop_yoga` | Do yoga | P3 |

### 20. Dates and times

| Clip | Animation | Priority |
| --- | --- | --- |
| `time_good_morning` | Good morning | P2 |
| `time_good_night` | Good night | P2 |
| `time_go_to_sleep` | Ask the user to go to sleep | P2 |
| `time_take_break` | Ask the user to take a break | P2 |
| `date_birthday` | Birthday | P3 |
| `date_new_year` | New Year | P3 |
| `date_christmas` | Christmas | P3 |
| `date_halloween` | Halloween | P3 |
| `date_day_of_dead` | Day of the Dead | P3 |

## What really makes it feel natural

- **Transitions:** having many clips matters less than none of them starting or ending abruptly.
- **Layers:** a wave that uses only the upper body works standing or sitting, so one clip does the job of several.
- **Randomness with memory:** avoid repeating the latest gestures, and vary speed and intervals.
- **Stillness:** doing something every 3 seconds gets tiring. It should be almost still most of the time.
- **Internal state:** energy and mood that change which gestures it picks.
