extends Node3D

# Raftar Rush — Native 3D Godot 4 Lahore Vertical Slice (Upgraded)
# Features expressive 3D character faces/hair/arms/outfits, Persian & Ragdoll cat faces/ears/tails,
# textured Lahore Station platforms/arches/signboards, textured "RR" Pakistani trains with headlights & bogies,
# Truck-Art Hoverboard, Chai Rush, Patang Glide, and looping Dhol + Tumbi music.

const LANE_X := [-2.6, 0.0, 2.6]
const CHAR_SPECS := [
	{"id": "ayaan", "name": "Ayaan", "shirt": Color(0.05, 0.48, 0.24), "pants": Color(0.12, 0.16, 0.23), "head": "spiky", "hair": Color(0.12, 0.08, 0.06)},
	{"id": "zain",  "name": "Zain",  "shirt": Color(0.90, 0.62, 0.09), "pants": Color(0.11, 0.21, 0.34), "head": "cap",   "hair": Color(0.10, 0.08, 0.07)},
	{"id": "zoya",  "name": "Zoya",  "shirt": Color(0.61, 0.13, 0.40), "pants": Color(0.99, 0.97, 0.92), "head": "dupatta", "hair": Color(0.14, 0.08, 0.05)},
	{"id": "hina",  "name": "Hina",  "shirt": Color(0.11, 0.48, 0.55), "pants": Color(0.12, 0.16, 0.23), "head": "hijab", "hair": Color(0.11, 0.48, 0.55)},
]
const CAT_SPECS := [
	{"id": "persian", "name": "Persian (Pari)", "fur": Color(1.0, 0.96, 0.92), "bandana": Color(0.85, 0.22, 0.16)},
	{"id": "ragdoll", "name": "Ragdoll (Milo)", "fur": Color(0.93, 0.88, 0.83), "bandana": Color(0.05, 0.48, 0.24)},
]
const POSTCARDS := ["Lahore Junction 1860", "Minar-e-Pakistan", "Garam Chai Stall", "Truck-Art Express"]
const SAVE_PATH := "user://raftar_save.json"

enum RunState { MENU, RUNNING, PAUSED, DEAD }
var state: RunState = RunState.MENU

var save_data := {
	"coins": 0, "best_dist": 0, "best_score": 0, "top_runs": [],
	"postcards": [], "char_id": "ayaan", "cat_id": "persian", "lang": "en"
}

var target_lane := 1
var lane_x := 0.0
var jump_t := 0.0
var slide_t := 0.0
var pursuer_t := 3.2
var speed := 17.0
var distance := 0.0
var score := 0.0
var run_coins := 0
var spawn_dist := 0.0
var run_time := 0.0
var powerups := {"magnet": 0.0, "mult": 0.0, "kite": 0.0, "chai": 0.0, "board": 0.0}

var touch_start := Vector2.ZERO
var touch_tracking := false
var last_tap_ms := 0

@onready var cam: Camera3D = $Camera3D
@onready var world_env: WorldEnvironment = $WorldEnvironment

# Textures
var tex_track: Texture2D
var tex_brick: Texture2D
var tex_sign: Texture2D
var tex_train_side: Texture2D
var tex_train_front: Texture2D
var tex_board: Texture2D

# Player 3D Nodes
var player_root: Node3D
var torso_mesh: MeshInstance3D
var hair_mesh: MeshInstance3D
var cap_mesh: MeshInstance3D
var scarf_mesh: MeshInstance3D
var hijab_mesh: MeshInstance3D
var leg_l: MeshInstance3D
var leg_r: MeshInstance3D
var arm_l: MeshInstance3D
var arm_r: MeshInstance3D
var board_mesh: MeshInstance3D
var kite_mesh: MeshInstance3D

# Cat 3D Nodes
var cat_root: Node3D
var cat_body_mesh: MeshInstance3D
var cat_head_mesh: MeshInstance3D
var cat_ear_l: MeshInstance3D
var cat_ear_r: MeshInstance3D
var cat_tail: MeshInstance3D
var cat_collar_mesh: MeshInstance3D

# Pursuer 3D Nodes
var tt_root: Node3D

# Scrolling World Pools
var track_beds: Array[MeshInstance3D] = []
var station_modules: Array[Node3D] = []
var gantries: Array[Node3D] = []
var entities: Array[Dictionary] = []

var mat_brick: StandardMaterial3D
var mat_green: StandardMaterial3D
var mat_train_side: StandardMaterial3D
var mat_train_front: StandardMaterial3D

# Audio
var bgm_player: AudioStreamPlayer
var sfx_coin: AudioStreamPlayer
var sfx_jump: AudioStreamPlayer
var sfx_crash: AudioStreamPlayer
var sfx_power: AudioStreamPlayer
var muted := false

# UI
var ui_layer: CanvasLayer
var menu_panel: Control
var hud_panel: Control
var results_panel: Control
var lbl_score: Label
var lbl_dist: Label
var lbl_coins: Label
var lbl_pu: Label
var lbl_toast: Label
var toast_t := 0.0
var lbl_bank: Label
var lbl_pc: Label
var lbl_res_reason: Label
var lbl_res_stats: Label
var lbl_top5: Label

func _ready() -> void:
	_load_save()
	_load_textures()
	_setup_audio()
	_build_3d_world()
	_build_ui()
	_apply_appearance()
	_refresh_ui()

func _load_save() -> void:
	if FileAccess.file_exists(SAVE_PATH):
		var txt := FileAccess.get_file_as_string(SAVE_PATH)
		var parsed = JSON.parse_string(txt)
		if typeof(parsed) == TYPE_DICTIONARY:
			for k in parsed.keys():
				save_data[k] = parsed[k]

func _write_save() -> void:
	var f := FileAccess.open(SAVE_PATH, FileAccess.WRITE)
	if f:
		f.store_string(JSON.stringify(save_data))
		f.close()

func _load_textures() -> void:
	tex_track = _safe_tex("res://assets/textures/track_bed.png")
	tex_brick = _safe_tex("res://assets/textures/lahore_brick.png")
	tex_sign = _safe_tex("res://assets/textures/sign_lahore.png")
	tex_train_side = _safe_tex("res://assets/textures/train_side.png")
	tex_train_front = _safe_tex("res://assets/textures/train_front.png")
	tex_board = _safe_tex("res://assets/textures/truck_art_board.png")

func _safe_tex(path: String) -> Texture2D:
	return load(path) if ResourceLoader.exists(path) else null

func _setup_audio() -> void:
	bgm_player = AudioStreamPlayer.new()
	bgm_player.stream = load("res://audio/bgm_lahore.wav") if ResourceLoader.exists("res://audio/bgm_lahore.wav") else null
	bgm_player.volume_db = -2.0
	add_child(bgm_player)
	if bgm_player.stream:
		bgm_player.finished.connect(func():
			if not muted:
				bgm_player.play()
		)
		bgm_player.play()

	sfx_coin = _make_sfx("res://audio/sfx_coin.wav", -4.0)
	sfx_jump = _make_sfx("res://audio/sfx_jump.wav", -2.0)
	sfx_crash = _make_sfx("res://audio/sfx_crash.wav", 0.0)
	sfx_power = _make_sfx("res://audio/sfx_power.wav", -1.0)

func _make_sfx(path: String, db: float) -> AudioStreamPlayer:
	var p := AudioStreamPlayer.new()
	if ResourceLoader.exists(path):
		p.stream = load(path)
	p.volume_db = db
	add_child(p)
	return p

func _build_3d_world() -> void:
	# Textured Scrolling Track Ballast + Sleepers
	var tmat := StandardMaterial3D.new()
	tmat.albedo_texture = tex_track
	tmat.uv1_scale = Vector3(1, 2, 1)
	for i in range(12):
		var tb := MeshInstance3D.new()
		var pm := PlaneMesh.new()
		pm.size = Vector2(9.2, 12.0)
		tb.mesh = pm
		tb.material_override = tmat
		tb.position = Vector3(0, 0.01, 6.0 - i * 12.0)
		add_child(tb)
		track_beds.append(tb)

	# Outer ground
	var g := MeshInstance3D.new()
	var gm := PlaneMesh.new()
	gm.size = Vector2(70, 180)
	g.mesh = gm
	var gmat := StandardMaterial3D.new()
	gmat.albedo_color = Color(0.24, 0.20, 0.17)
	g.material_override = gmat
	g.position = Vector3(0, -0.02, -55)
	add_child(g)

	# 3 Steel Railway Lanes
	var rmat := StandardMaterial3D.new()
	rmat.albedo_color = Color(0.82, 0.86, 0.92)
	rmat.metallic = 0.75
	rmat.roughness = 0.25
	for lx in LANE_X:
		for dx in [-0.65, 0.65]:
			var r := MeshInstance3D.new()
			var bm := BoxMesh.new()
			bm.size = Vector3(0.11, 0.10, 160)
			r.mesh = bm
			r.material_override = rmat
			r.position = Vector3(lx + dx, 0.05, -55)
			add_child(r)

	# Station Materials & Train Materials
	mat_brick = StandardMaterial3D.new()
	mat_brick.albedo_texture = tex_brick
	mat_brick.albedo_color = Color(0.95, 0.85, 0.80)
	mat_green = StandardMaterial3D.new()
	mat_green.albedo_color = Color(0.12, 0.52, 0.24)

	mat_train_side = StandardMaterial3D.new()
	mat_train_side.albedo_texture = tex_train_side
	mat_train_front = StandardMaterial3D.new()
	mat_train_front.albedo_texture = tex_train_front

	var sign_mat := StandardMaterial3D.new()
	sign_mat.albedo_texture = tex_sign

	# Lahore Station Modules (Platforms + Pillars + Canopies + Signboards + Chai Stalls)
	for i in range(10):
		var mod := Node3D.new()
		mod.position = Vector3(0, 0, -i * 14.0)
		for side in [-1.0, 1.0]:
			var plat := MeshInstance3D.new()
			var pbm := BoxMesh.new()
			pbm.size = Vector3(4.5, 1.15, 13.5)
			plat.mesh = pbm
			plat.material_override = mat_brick
			plat.position = Vector3(side * 6.9, 0.57, 0)
			mod.add_child(plat)

			# Arch Pillars + Roof Canopy
			var pillar := _make_box(Vector3(0.45, 4.2, 0.45), Color(0.86, 0.74, 0.55))
			pillar.position = Vector3(side * 5.6, 2.8, 0)
			mod.add_child(pillar)

			var roof := _make_box(Vector3(3.8, 0.25, 13.5), Color(0.05, 0.45, 0.22))
			roof.position = Vector3(side * 6.6, 4.9, 0)
			mod.add_child(roof)

			# "LAHORE JUNCTION" Signboard every 2nd module
			if i % 2 == 0:
				var sb := MeshInstance3D.new()
				var sbm := BoxMesh.new()
				sbm.size = Vector3(0.14, 1.1, 2.8)
				sb.mesh = sbm
				sb.material_override = sign_mat
				sb.position = Vector3(side * 5.2, 3.6, 0)
				mod.add_child(sb)

			# Chai Stall on every 3rd module
			if i % 3 == 1 and side < 0:
				var stall := _make_box(Vector3(1.8, 1.4, 2.4), Color(0.85, 0.52, 0.14))
				stall.position = Vector3(-5.8, 1.85, 3.0)
				mod.add_child(stall)
				var awning := _make_box(Vector3(2.2, 0.2, 2.8), Color(0.85, 0.22, 0.16))
				awning.position = Vector3(-5.8, 3.1, 3.0)
				mod.add_child(awning)

		add_child(mod)
		station_modules.append(mod)

	# Overhead Signal Gantries
	for i in range(4):
		var g_node := Node3D.new()
		g_node.position = Vector3(0, 0, -25.0 - i * 32.0)
		var bar := _make_box(Vector3(10.5, 0.28, 0.28), Color(0.25, 0.30, 0.36))
		bar.position = Vector3(0, 5.4, 0)
		g_node.add_child(bar)
		for lx in LANE_X:
			var sig := _make_box(Vector3(0.35, 0.7, 0.3), Color(0.1, 0.1, 0.12))
			sig.position = Vector3(lx, 4.95, 0)
			g_node.add_child(sig)
			var light := _make_emissive_sphere(0.12, Color(0.1, 0.95, 0.35))
			light.position = Vector3(lx, 4.85, 0.16)
			g_node.add_child(light)
		add_child(g_node)
		gantries.append(g_node)

	# Minar-e-Pakistan Tiered Monument on Horizon
	var minar := Node3D.new()
	minar.position = Vector3(17, 0, -82)
	var base := _make_box(Vector3(6, 2.5, 6), Color(0.85, 0.80, 0.72))
	base.position.y = 1.25; minar.add_child(base)
	var tower := MeshInstance3D.new()
	var cm := CylinderMesh.new()
	cm.top_radius = 0.35; cm.bottom_radius = 1.8; cm.height = 17.0
	tower.mesh = cm; tower.position.y = 10.5; minar.add_child(tower)
	add_child(minar)

	# --- Expressive 3D Player Rig (Face, Eyes, Mouth, Hair/Hijab/Cap, Arms, Sneakers) ---
	player_root = Node3D.new()
	add_child(player_root)

	torso_mesh = _make_box(Vector3(0.68, 0.82, 0.38), Color(0.05, 0.48, 0.24))
	torso_mesh.position = Vector3(0, 1.15, 0)
	player_root.add_child(torso_mesh)

	# Backpack
	var pack := _make_box(Vector3(0.50, 0.58, 0.22), Color(0.14, 0.20, 0.32))
	pack.position = Vector3(0, 1.20, 0.28)
	player_root.add_child(pack)

	# Head + Face (Front is -Z)
	var head_node := Node3D.new()
	head_node.position = Vector3(0, 1.84, 0)
	player_root.add_child(head_node)

	var head_m := _make_sphere(0.28, Color(0.96, 0.78, 0.63))
	head_node.add_child(head_m)

	# Eyes + Pupils + Brows + Smile on -Z face
	for ex in [-0.10, 0.10]:
		var eye_w := _make_sphere(0.055, Color(1, 1, 1))
		eye_w.position = Vector3(ex, 0.04, -0.24)
		head_node.add_child(eye_w)
		var pupil := _make_sphere(0.032, Color(0.10, 0.08, 0.07))
		pupil.position = Vector3(ex, 0.04, -0.285)
		head_node.add_child(pupil)
		var brow := _make_box(Vector3(0.09, 0.022, 0.02), Color(0.10, 0.08, 0.07))
		brow.position = Vector3(ex, 0.11, -0.26)
		head_node.add_child(brow)

	var smile := _make_box(Vector3(0.12, 0.025, 0.02), Color(0.75, 0.25, 0.25))
	smile.position = Vector3(0, -0.09, -0.265)
	head_node.add_child(smile)

	# Hair / Cap / Dupatta / Hijab variants
	hair_mesh = _make_sphere(0.30, Color(0.12, 0.08, 0.06))
	hair_mesh.scale = Vector3(1.05, 0.95, 1.05)
	hair_mesh.position = Vector3(0, 0.09, 0.03)
	head_node.add_child(hair_mesh)

	cap_mesh = _make_box(Vector3(0.46, 0.14, 0.50), Color(0.11, 0.21, 0.34))
	cap_mesh.position = Vector3(0, 0.22, 0.04)
	head_node.add_child(cap_mesh)

	scarf_mesh = _make_box(Vector3(0.68, 0.28, 0.52), Color(0.92, 0.30, 0.58))
	scarf_mesh.position = Vector3(0, -0.22, 0.14)
	head_node.add_child(scarf_mesh)

	hijab_mesh = _make_sphere(0.33, Color(0.11, 0.48, 0.55))
	hijab_mesh.position = Vector3(0, 0.04, 0.03)
	head_node.add_child(hijab_mesh)

	# Arms
	arm_l = _make_box(Vector3(0.18, 0.64, 0.18), Color(0.05, 0.48, 0.24))
	arm_l.position = Vector3(-0.46, 1.15, 0)
	player_root.add_child(arm_l)
	arm_r = _make_box(Vector3(0.18, 0.64, 0.18), Color(0.05, 0.48, 0.24))
	arm_r.position = Vector3(0.46, 1.15, 0)
	player_root.add_child(arm_r)

	# Legs + White Sneakers
	leg_l = _make_box(Vector3(0.24, 0.72, 0.24), Color(0.12, 0.16, 0.23))
	leg_l.position = Vector3(-0.18, 0.36, 0)
	var shoe_l := _make_box(Vector3(0.26, 0.16, 0.34), Color(0.96, 0.96, 0.96))
	shoe_l.position = Vector3(0, -0.32, -0.05); leg_l.add_child(shoe_l)
	player_root.add_child(leg_l)

	leg_r = _make_box(Vector3(0.24, 0.72, 0.24), Color(0.12, 0.16, 0.23))
	leg_r.position = Vector3(0.18, 0.36, 0)
	var shoe_r := _make_box(Vector3(0.26, 0.16, 0.34), Color(0.96, 0.96, 0.96))
	shoe_r.position = Vector3(0, -0.32, -0.05); leg_r.add_child(shoe_r)
	player_root.add_child(leg_r)

	# Textured Truck-Art Hoverboard
	board_mesh = MeshInstance3D.new()
	var bbm := BoxMesh.new()
	bbm.size = Vector3(1.05, 0.1, 2.1)
	board_mesh.mesh = bbm
	var bmat := StandardMaterial3D.new()
	bmat.albedo_texture = tex_board
	board_mesh.material_override = bmat
	board_mesh.position = Vector3(0, 0.08, 0)
	board_mesh.visible = false
	player_root.add_child(board_mesh)

	# Patang Kite
	kite_mesh = _make_box(Vector3(1.25, 0.08, 1.25), Color(0.97, 0.73, 0.14))
	kite_mesh.position = Vector3(0, 2.8, -0.4)
	kite_mesh.rotation_degrees = Vector3(15, 45, 0)
	kite_mesh.visible = false
	player_root.add_child(kite_mesh)

	# --- Fluffy Cat Companion (Ears, Blue Eyes, Nose, Bandana, Tail) ---
	cat_root = Node3D.new()
	add_child(cat_root)
	cat_body_mesh = _make_sphere(0.28, Color(1, 0.96, 0.92))
	cat_body_mesh.scale = Vector3(0.9, 0.85, 1.25)
	cat_body_mesh.position = Vector3(0, 0.26, 0)
	cat_root.add_child(cat_body_mesh)

	cat_head_mesh = _make_sphere(0.22, Color(1, 0.96, 0.92))
	cat_head_mesh.position = Vector3(0, 0.48, -0.22)
	cat_root.add_child(cat_head_mesh)

	for ex in [-0.12, 0.12]:
		var ear := _make_box(Vector3(0.10, 0.14, 0.06), Color(1, 0.92, 0.88))
		ear.position = Vector3(ex, 0.67, -0.22)
		cat_root.add_child(ear)
		var ceye := _make_sphere(0.04, Color(0.20, 0.65, 0.98))
		ceye.position = Vector3(ex * 0.75, 0.50, -0.41)
		cat_root.add_child(ceye)

	var nose := _make_sphere(0.03, Color(0.95, 0.45, 0.55))
	nose.position = Vector3(0, 0.45, -0.43)
	cat_root.add_child(nose)

	cat_collar_mesh = _make_box(Vector3(0.36, 0.12, 0.18), Color(0.85, 0.22, 0.16))
	cat_collar_mesh.position = Vector3(0, 0.36, -0.18)
	cat_root.add_child(cat_collar_mesh)

	cat_tail = _make_box(Vector3(0.10, 0.42, 0.10), Color(1, 0.96, 0.92))
	cat_tail.position = Vector3(0, 0.42, 0.34)
	cat_tail.rotation_degrees = Vector3(-30, 0, 0)
	cat_root.add_child(cat_tail)

	# --- Comedic T.T. Pursuer (Uniform, Cap, Mustache, Eyes) ---
	tt_root = Node3D.new()
	add_child(tt_root)
	var tt_b := _make_box(Vector3(0.65, 1.05, 0.4), Color(0.07, 0.11, 0.20))
	tt_b.position = Vector3(0, 0.85, 0); tt_root.add_child(tt_b)
	var tt_head := _make_sphere(0.26, Color(0.94, 0.75, 0.60))
	tt_head.position = Vector3(0, 1.62, 0); tt_root.add_child(tt_head)
	var tt_stache := _make_box(Vector3(0.22, 0.05, 0.05), Color(0.1, 0.1, 0.1))
	tt_stache.position = Vector3(0, 1.56, -0.25); tt_root.add_child(tt_stache)
	var tt_h := _make_box(Vector3(0.52, 0.14, 0.52), Color(0.97, 0.73, 0.14))
	tt_h.position = Vector3(0, 1.88, 0); tt_root.add_child(tt_h)
	tt_root.position = Vector3(0, 0, 3.5)

func _make_box(sz: Vector3, col: Color) -> MeshInstance3D:
	var m := MeshInstance3D.new()
	var bm := BoxMesh.new()
	bm.size = sz
	m.mesh = bm
	var mat := StandardMaterial3D.new()
	mat.albedo_color = col
	m.material_override = mat
	return m

func _make_sphere(rad: float, col: Color) -> MeshInstance3D:
	var m := MeshInstance3D.new()
	var sm := SphereMesh.new()
	sm.radius = rad; sm.height = rad * 2.0
	m.mesh = sm
	var mat := StandardMaterial3D.new()
	mat.albedo_color = col
	m.material_override = mat
	return m

func _make_emissive_sphere(rad: float, col: Color) -> MeshInstance3D:
	var m := _make_sphere(rad, col)
	var mat := m.material_override as StandardMaterial3D
	mat.emission_enabled = true
	mat.emission = col
	mat.emission_energy_multiplier = 2.0
	return m

func _build_ui() -> void:
	ui_layer = CanvasLayer.new()
	add_child(ui_layer)

	menu_panel = ColorRect.new()
	menu_panel.set_anchors_preset(Control.PRESET_FULL_RECT)
	menu_panel.color = Color(0.04, 0.08, 0.18, 0.84)
	ui_layer.add_child(menu_panel)

	var vbox := VBoxContainer.new()
	vbox.set_anchors_preset(Control.PRESET_FULL_RECT)
	vbox.offset_left = 32; vbox.offset_right = -32; vbox.offset_top = 42; vbox.offset_bottom = -32
	vbox.add_theme_constant_override("separation", 12)
	menu_panel.add_child(vbox)

	if ResourceLoader.exists("res://assets/concept_1.png"):
		var tex := TextureRect.new()
		tex.texture = load("res://assets/concept_1.png")
		tex.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
		tex.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
		tex.custom_minimum_size = Vector2(0, 230)
		vbox.add_child(tex)

	var title := Label.new()
	title.text = "RAFTAR RUSH 3D"
	title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	title.add_theme_font_size_override("font_size", 38)
	title.add_theme_color_override("font_color", Color(1.0, 0.82, 0.25))
	vbox.add_child(title)

	lbl_bank = Label.new()
	lbl_bank.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	lbl_bank.add_theme_font_size_override("font_size", 22)
	vbox.add_child(lbl_bank)

	var char_row := HBoxContainer.new()
	char_row.alignment = BoxContainer.ALIGNMENT_CENTER
	char_row.add_theme_constant_override("separation", 8)
	vbox.add_child(char_row)
	for c in CHAR_SPECS:
		var b := Button.new()
		b.text = c["name"]; b.custom_minimum_size = Vector2(120, 48)
		var cid: String = c["id"]
		b.pressed.connect(func(): save_data["char_id"] = cid; _write_save(); _apply_appearance(); _refresh_ui())
		char_row.add_child(b)

	var cat_row := HBoxContainer.new()
	cat_row.alignment = BoxContainer.ALIGNMENT_CENTER
	cat_row.add_theme_constant_override("separation", 10)
	vbox.add_child(cat_row)
	for c in CAT_SPECS:
		var b := Button.new()
		b.text = c["name"]; b.custom_minimum_size = Vector2(180, 48)
		var cat_id: String = c["id"]
		b.pressed.connect(func(): save_data["cat_id"] = cat_id; _write_save(); _apply_appearance(); _refresh_ui())
		cat_row.add_child(b)

	lbl_pc = Label.new()
	lbl_pc.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	lbl_pc.autowrap_mode = TextServer.AUTOWRAP_WORD
	vbox.add_child(lbl_pc)

	var play_btn := Button.new()
	play_btn.text = "PLAY LAHORE RUN"
	play_btn.custom_minimum_size = Vector2(0, 72)
	play_btn.add_theme_font_size_override("font_size", 26)
	play_btn.pressed.connect(_start_run)
	vbox.add_child(play_btn)

	# HUD
	hud_panel = Control.new()
	hud_panel.set_anchors_preset(Control.PRESET_FULL_RECT)
	hud_panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
	hud_panel.visible = false
	ui_layer.add_child(hud_panel)

	lbl_score = Label.new(); lbl_score.position = Vector2(24, 24)
	lbl_score.add_theme_font_size_override("font_size", 30)
	hud_panel.add_child(lbl_score)

	lbl_dist = Label.new(); lbl_dist.position = Vector2(24, 62)
	lbl_dist.add_theme_font_size_override("font_size", 20)
	hud_panel.add_child(lbl_dist)

	lbl_coins = Label.new(); lbl_coins.set_anchors_preset(Control.PRESET_TOP_RIGHT)
	lbl_coins.offset_left = -220; lbl_coins.offset_top = 24; lbl_coins.offset_right = -24
	lbl_coins.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	lbl_coins.add_theme_font_size_override("font_size", 28)
	lbl_coins.add_theme_color_override("font_color", Color(1.0, 0.85, 0.3))
	hud_panel.add_child(lbl_coins)

	lbl_pu = Label.new(); lbl_pu.position = Vector2(24, 100)
	lbl_pu.add_theme_font_size_override("font_size", 20)
	lbl_pu.add_theme_color_override("font_color", Color(0.55, 0.95, 0.7))
	hud_panel.add_child(lbl_pu)

	var board_btn := Button.new()
	board_btn.text = "HOVERBOARD"
	board_btn.set_anchors_preset(Control.PRESET_BOTTOM_RIGHT)
	board_btn.offset_left = -200; board_btn.offset_top = -96; board_btn.offset_right = -24; board_btn.offset_bottom = -24
	board_btn.pressed.connect(_activate_board)
	hud_panel.add_child(board_btn)

	lbl_toast = Label.new()
	lbl_toast.set_anchors_preset(Control.PRESET_CENTER_BOTTOM)
	lbl_toast.offset_left = -280; lbl_toast.offset_right = 280; lbl_toast.offset_top = -170; lbl_toast.offset_bottom = -120
	lbl_toast.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	lbl_toast.add_theme_font_size_override("font_size", 24)
	lbl_toast.add_theme_color_override("font_color", Color(1.0, 0.88, 0.35))
	lbl_toast.visible = false
	hud_panel.add_child(lbl_toast)

	# Results
	results_panel = ColorRect.new()
	results_panel.set_anchors_preset(Control.PRESET_FULL_RECT)
	results_panel.color = Color(0.04, 0.08, 0.18, 0.92)
	results_panel.visible = false
	ui_layer.add_child(results_panel)

	var rv := VBoxContainer.new()
	rv.set_anchors_preset(Control.PRESET_FULL_RECT)
	rv.offset_left = 40; rv.offset_right = -40; rv.offset_top = 80; rv.offset_bottom = -60
	rv.add_theme_constant_override("separation", 18)
	results_panel.add_child(rv)

	lbl_res_reason = Label.new(); lbl_res_reason.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	lbl_res_reason.add_theme_font_size_override("font_size", 26)
	lbl_res_reason.add_theme_color_override("font_color", Color(1.0, 0.65, 0.6))
	rv.add_child(lbl_res_reason)

	lbl_res_stats = Label.new(); lbl_res_stats.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	lbl_res_stats.add_theme_font_size_override("font_size", 28)
	rv.add_child(lbl_res_stats)

	lbl_top5 = Label.new(); lbl_top5.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	lbl_top5.add_theme_font_size_override("font_size", 20)
	rv.add_child(lbl_top5)

	var retry_btn := Button.new(); retry_btn.text = "RUN AGAIN"
	retry_btn.custom_minimum_size = Vector2(0, 72)
	retry_btn.add_theme_font_size_override("font_size", 26)
	retry_btn.pressed.connect(_start_run)
	rv.add_child(retry_btn)

	var home_btn := Button.new(); home_btn.text = "BACK TO MENU"
	home_btn.custom_minimum_size = Vector2(0, 56)
	home_btn.pressed.connect(func():
		state = RunState.MENU; _clear_entities()
		results_panel.visible = false; hud_panel.visible = false; menu_panel.visible = true
		_refresh_ui()
	)
	rv.add_child(home_btn)

func _apply_appearance() -> void:
	for c in CHAR_SPECS:
		if c["id"] == save_data["char_id"]:
			(torso_mesh.material_override as StandardMaterial3D).albedo_color = c["shirt"]
			(arm_l.material_override as StandardMaterial3D).albedo_color = c["shirt"]
			(arm_r.material_override as StandardMaterial3D).albedo_color = c["shirt"]
			(leg_l.material_override as StandardMaterial3D).albedo_color = c["pants"]
			(leg_r.material_override as StandardMaterial3D).albedo_color = c["pants"]
			(hair_mesh.material_override as StandardMaterial3D).albedo_color = c["hair"]
			hair_mesh.visible = c["head"] in ["spiky", "dupatta"]
			cap_mesh.visible = c["head"] == "cap"
			scarf_mesh.visible = c["head"] == "dupatta"
			hijab_mesh.visible = c["head"] == "hijab"
	for c in CAT_SPECS:
		if c["id"] == save_data["cat_id"]:
			(cat_body_mesh.material_override as StandardMaterial3D).albedo_color = c["fur"]
			(cat_head_mesh.material_override as StandardMaterial3D).albedo_color = c["fur"]
			(cat_tail.material_override as StandardMaterial3D).albedo_color = c["fur"]
			(cat_collar_mesh.material_override as StandardMaterial3D).albedo_color = c["bandana"]

func _refresh_ui() -> void:
	lbl_bank.text = "Coins: %d  |  Best: %dm" % [int(save_data["coins"]), int(save_data["best_dist"])]
	var pcs: Array = save_data["postcards"]
	lbl_pc.text = "Postcards (%d/4): %s" % [pcs.size(), ", ".join(pcs) if pcs.size() > 0 else "Collect envelopes on track"]

func _show_toast(msg: String) -> void:
	lbl_toast.text = msg; lbl_toast.visible = true; toast_t = 2.2

func _activate_board() -> void:
	if state != RunState.RUNNING or powerups["board"] > 0.0: return
	powerups["board"] = 10.0
	if sfx_power: sfx_power.play()
	_show_toast("Truck-Art Hoverboard!")

func _start_run() -> void:
	_clear_entities()
	state = RunState.RUNNING
	target_lane = 1; lane_x = 0.0; jump_t = 0.0; slide_t = 0.0; pursuer_t = 3.2
	speed = 17.0; distance = 0.0; score = 0.0; run_coins = 0; spawn_dist = 0.0; run_time = 0.0
	powerups = {"magnet": 0.0, "mult": 0.0, "kite": 0.0, "chai": 0.0, "board": 0.0}
	menu_panel.visible = false; results_panel.visible = false; hud_panel.visible = true

func _end_run(reason: String) -> void:
	state = RunState.DEAD
	if sfx_crash: sfx_crash.play()
	var d := int(distance); var s := int(score)
	save_data["coins"] = int(save_data["coins"]) + run_coins
	if d > int(save_data["best_dist"]): save_data["best_dist"] = d
	if s > int(save_data["best_score"]): save_data["best_score"] = s
	var top: Array = save_data["top_runs"]
	top.append({"char": save_data["char_id"], "dist": d, "score": s})
	top.sort_custom(func(a, b): return int(a["score"]) > int(b["score"]))
	if top.size() > 5: top.resize(5)
	save_data["top_runs"] = top
	_write_save()

	lbl_res_reason.text = reason
	lbl_res_stats.text = "Score: %d   |   %dm   |   +%d Coins" % [s, d, run_coins]
	var lines: Array[String] = ["Local Top 5:"]
	for i in range(top.size()):
		lines.append("#%d %s — %d pts (%dm)" % [i + 1, str(top[i]["char"]).capitalize(), int(top[i]["score"]), int(top[i]["dist"])])
	lbl_top5.text = "\n".join(lines)
	results_panel.visible = true

func _clear_entities() -> void:
	for e in entities:
		if is_instance_valid(e["node"]): e["node"].queue_free()
	entities.clear()

func _spawn_row(z: float) -> void:
	var blocked := [false, false, false]
	var r := randf()
	if r < 0.40:
		var l := randi() % 3
		var tr := Node3D.new()
		# Detailed Pakistani "RR" Locomotive + Bogies + Dual Glowing Headlights
		var body := MeshInstance3D.new()
		var bbm := BoxMesh.new()
		bbm.size = Vector3(2.15, 2.55, 10.2)
		body.mesh = bbm
		body.material_override = mat_train_side
		body.position = Vector3(0, 1.55, 0)
		tr.add_child(body)

		var front_plate := MeshInstance3D.new()
		var fpm := BoxMesh.new()
		fpm.size = Vector3(2.16, 2.56, 0.14)
		front_plate.mesh = fpm
		front_plate.material_override = mat_train_front
		front_plate.position = Vector3(0, 1.55, 5.1)
		tr.add_child(front_plate)

		for hlx in [-0.65, 0.65]:
			var hl := _make_emissive_sphere(0.18, Color(1.0, 0.95, 0.6))
			hl.position = Vector3(hlx, 0.95, 5.18)
			tr.add_child(hl)

		# Bogie wheels
		for wz in [-3.4, -1.6, 1.6, 3.4]:
			var bogie := _make_box(Vector3(1.9, 0.38, 0.7), Color(0.12, 0.14, 0.18))
			bogie.position = Vector3(0, 0.22, wz)
			tr.add_child(bogie)

		tr.position = Vector3(LANE_X[l], 0, z - 4.5)
		add_child(tr)
		entities.append({"node": tr, "kind": "train", "lane": l, "z": z - 4.5})
		blocked[l] = true
	elif r < 0.74:
		var l := randi() % 3
		var is_gantry := randf() < 0.45
		var node := Node3D.new()
		if is_gantry:
			var bar := _make_box(Vector3(2.2, 0.5, 0.35), Color(0.96, 0.62, 0.04))
			bar.position = Vector3(0, 1.65, 0); node.add_child(bar)
			for px in [-1.0, 1.0]:
				var post := _make_box(Vector3(0.16, 1.9, 0.16), Color(0.28, 0.34, 0.42))
				post.position = Vector3(px, 0.95, 0); node.add_child(post)
		else:
			var bar := _make_box(Vector3(2.1, 0.9, 0.35), Color(0.85, 0.22, 0.16))
			bar.position = Vector3(0, 0.45, 0); node.add_child(bar)
			var stripe := _make_box(Vector3(2.12, 0.22, 0.37), Color(1, 1, 1))
			stripe.position = Vector3(0, 0.62, 0); node.add_child(stripe)
		node.position = Vector3(LANE_X[l], 0, z)
		add_child(node)
		entities.append({"node": node, "kind": "gantry" if is_gantry else "barrier", "lane": l, "z": z})
		blocked[l] = true
	else:
		var l := 0 if randf() < 0.5 else 2
		var cr := _make_box(Vector3(1.3, 1.0, 1.3), Color(0.71, 0.33, 0.04))
		cr.position = Vector3(LANE_X[l], 0.5, z)
		add_child(cr)
		entities.append({"node": cr, "kind": "crate", "lane": l, "z": z})
		blocked[l] = true

	var clear_lanes: Array[int] = []
	for i in range(3):
		if not blocked[i]: clear_lanes.append(i)
	var cl := clear_lanes[randi() % clear_lanes.size()]
	for i in range(3):
		var cm := _make_sphere(0.30, Color(1.0, 0.82, 0.28))
		cm.scale = Vector3(1, 1, 0.3)
		cm.position = Vector3(LANE_X[cl], 2.4 if powerups["kite"] > 0.0 else 0.7, z - i * 2.5)
		add_child(cm)
		entities.append({"node": cm, "kind": "coin", "lane": cl, "z": z - i * 2.5})

	if randf() < 0.16:
		var kinds := ["chai", "magnet", "kite", "mult", "postcard"]
		var sub: String = kinds[randi() % kinds.size()]
		var col := Color(0.99, 0.97, 0.92) if sub == "postcard" else Color(0.96, 0.62, 0.04)
		var pm := _make_emissive_sphere(0.38, col)
		pm.position = Vector3(LANE_X[cl], 0.95, z - 8.0)
		add_child(pm)
		entities.append({"node": pm, "kind": "pickup", "subtype": sub, "lane": cl, "z": z - 8.0})

func _input(event: InputEvent) -> void:
	if state != RunState.RUNNING: return
	if event is InputEventKey and event.pressed:
		if event.keycode in [KEY_LEFT, KEY_A]: _do_dir("left")
		elif event.keycode in [KEY_RIGHT, KEY_D]: _do_dir("right")
		elif event.keycode in [KEY_UP, KEY_W]: _do_dir("up")
		elif event.keycode in [KEY_DOWN, KEY_S]: _do_dir("down")
		elif event.keycode == KEY_SPACE: _activate_board()
	elif event is InputEventScreenTouch:
		if event.pressed: touch_start = event.position; touch_tracking = true
		else:
			if touch_tracking:
				var now_ms := Time.get_ticks_msec()
				if now_ms - last_tap_ms < 280: _activate_board()
				last_tap_ms = now_ms
			touch_tracking = false
	elif event is InputEventScreenDrag and touch_tracking:
		var delta: Vector2 = event.position - touch_start
		if delta.length() > 36.0:
			touch_tracking = false
			if abs(delta.x) > abs(delta.y): _do_dir("right" if delta.x > 0 else "left")
			else: _do_dir("up" if delta.y < 0 else "down")

func _do_dir(dir: String) -> void:
	if dir == "left" and target_lane > 0: target_lane -= 1
	elif dir == "right" and target_lane < 2: target_lane += 1
	elif dir == "up" and jump_t <= 0.0 and powerups["kite"] <= 0.0:
		jump_t = 0.56; slide_t = 0.0
		if sfx_jump: sfx_jump.play()
	elif dir == "down":
		slide_t = 0.58; jump_t = 0.0

func _process(delta: float) -> void:
	if toast_t > 0.0:
		toast_t -= delta
		if toast_t <= 0.0: lbl_toast.visible = false

	if state != RunState.RUNNING:
		return

	run_time += delta
	speed = min(31.0, speed + 0.14 * delta)
	var eff_speed := speed * (1.38 if powerups["chai"] > 0.0 else 1.0)
	var dz := eff_speed * delta
	distance += dz
	score += dz * 10.0 * (2.0 if powerups["mult"] > 0.0 else 1.0)
	spawn_dist += dz

	var in_punjab := (int(distance / 600.0) % 2) == 1
	var tod := int(distance / 450.0) % 3
	var sky := Color(0.43, 0.71, 1.0) if tod == 0 else (Color(0.96, 0.62, 0.04) if tod == 1 else Color(0.12, 0.16, 0.32))
	world_env.environment.background_color = sky
	world_env.environment.fog_light_color = sky

	lane_x = lerp(lane_x, LANE_X[target_lane], min(1.0, delta * 15.0))
	if jump_t > 0.0: jump_t = max(0.0, jump_t - delta)
	if slide_t > 0.0: slide_t = max(0.0, slide_t - delta)
	if pursuer_t > 0.0: pursuer_t = max(0.0, pursuer_t - delta)
	for k in powerups.keys():
		if powerups[k] > 0.0: powerups[k] = max(0.0, powerups[k] - delta)

	var py := 2.2 if powerups["kite"] > 0.0 else (sin((jump_t / 0.56) * PI) * 2.1 if jump_t > 0.0 else 0.0)
	player_root.position = Vector3(lane_x, py, 0)
	player_root.scale.y = 0.55 if slide_t > 0.0 else 1.0
	board_mesh.visible = powerups["board"] > 0.0
	kite_mesh.visible = powerups["kite"] > 0.0

	var swing := sin(run_time * 16.0) * 0.5
	leg_l.rotation.x = swing; leg_r.rotation.x = -swing
	arm_l.rotation.x = -swing; arm_r.rotation.x = swing

	cat_root.position = Vector3(lane_x + 0.95, abs(sin(run_time * 14.0)) * 0.18 + py * 0.5, 0.5)
	cat_tail.rotation.z = sin(run_time * 10.0) * 0.35
	tt_root.visible = pursuer_t > 0.0
	tt_root.position = Vector3(lane_x - 0.5, 0, 2.2 + (4.0 - pursuer_t) * 0.4)

	cam.position.x = lerp(cam.position.x, lane_x * 0.45, delta * 8.0)
	cam.position.y = lerp(cam.position.y, 4.4 + py * 0.4, delta * 8.0)

	for tb in track_beds:
		tb.position.z += dz
		if tb.position.z > 12.0: tb.position.z -= 144.0
	for m in station_modules:
		m.position.z += dz
		if m.position.z > 14.0: m.position.z -= 140.0
	for g_node in gantries:
		g_node.position.z += dz
		if g_node.position.z > 10.0: g_node.position.z -= 128.0

	if spawn_dist >= 16.0:
		spawn_dist = 0.0
		_spawn_row(-85.0)

	for i in range(entities.size() - 1, -1, -1):
		var e: Dictionary = entities[i]
		var n: Node3D = e["node"]
		var move := dz * 1.4 if e["kind"] == "train" else dz
		e["z"] += move; n.position.z = e["z"]
		if e["kind"] in ["coin", "pickup"]: n.rotation.y += delta * 3.0
		if e["kind"] == "coin" and powerups["magnet"] > 0.0 and e["z"] > -14.0 and e["z"] < 1.0:
			n.position.x = lerp(n.position.x, lane_x, delta * 10.0)

		var hit_z: bool = (e["z"] > -5.5 and e["z"] < 5.5) if e["kind"] == "train" else (e["z"] > -0.9 and e["z"] < 0.9)
		var hit_x: bool = abs(n.position.x - lane_x) < 1.1
		if hit_z and hit_x:
			if e["kind"] == "coin":
				run_coins += 1; score += 25.0
				if sfx_coin: sfx_coin.play()
				n.queue_free(); entities.remove_at(i); continue
			elif e["kind"] == "pickup":
				var sub: String = e["subtype"]
				if sub == "chai": powerups["chai"] = 5.5; _show_toast("Chai Rush!")
				elif sub == "magnet": powerups["magnet"] = 8.0; _show_toast("Coin Magnet!")
				elif sub == "kite": powerups["kite"] = 6.0; _show_toast("Patang Glide!")
				elif sub == "mult": powerups["mult"] = 10.0; _show_toast("2x Score!")
				elif sub == "postcard":
					var pcs: Array = save_data["postcards"]
					var added := false
					for card in POSTCARDS:
						if not pcs.has(card):
							pcs.append(card); _write_save(); _show_toast("Postcard: " + card); added = true; break
					if not added:
						run_coins += 25; _show_toast("+25 Coins!")
				if sfx_power: sfx_power.play()
				n.queue_free(); entities.remove_at(i); continue
			elif py < 1.45:
				if e["kind"] == "barrier" and jump_t > 0.0 and py > 0.85: continue
				if e["kind"] == "gantry" and slide_t > 0.0: continue
				n.queue_free(); entities.remove_at(i)
				if powerups["chai"] > 0.0: score += 100.0
				elif powerups["board"] > 0.0: powerups["board"] = 0.0; _show_toast("Hoverboard Saved You!")
				elif e["kind"] == "crate":
					if pursuer_t > 0.0: _end_run("Stumbled twice — caught by the T.T.!"); break
					pursuer_t = 4.0; _show_toast("Stumbled! T.T. is close!")
				else:
					_end_run("Watch out for the Lahore Express!" if e["kind"] == "train" else "Crashed into an obstacle!"); break
		if e["z"] > 10.0:
			n.queue_free(); entities.remove_at(i)

	lbl_score.text = "Score: %d" % int(score)
	lbl_dist.text = "%dm  •  %s" % [int(distance), "Punjab" if in_punjab else "Lahore"]
	lbl_coins.text = "Coins: %d" % run_coins
	var pu_lines: Array[String] = []
	for k in powerups.keys():
		if powerups[k] > 0.0:
			pu_lines.append("%s: %.1fs" % [k.capitalize(), powerups[k]])
	lbl_pu.text = "\n".join(pu_lines)
