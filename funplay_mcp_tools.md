# Herramientas del MCP Funplay (`funplay-nexobank`)

Listado completo de las **185 herramientas** disponibles a través del servidor MCP `funplay-nexobank` en esta sesión.

| # | Herramienta | Descripción |
|---|---|---|
| 1 | `add_component` | Agrega un componente a un `GameObject` y devuelve el `instanceId` del nuevo componente. |
| 2 | `add_component_to_many` | Agrega un componente del tipo indicado a múltiples `GameObject` en una sola operación con soporte de Undo. |
| 3 | `add_layer` | Agrega una nueva capa (layer) en el primer slot de usuario libre (8–31). |
| 4 | `add_tag` | Agrega una nueva etiqueta (tag) al `TagManager` (no hace nada si ya existe). |
| 5 | `analyze_scene_complexity` | Analiza la escena actual en busca de cuellos de botella de rendimiento (triángulos, materiales y componentes). |
| 6 | `assign_animator` | Asigna un `Animator Controller` a un `GameObject`. |
| 7 | `assign_material` | Asigna un material al renderer de un `GameObject`. |
| 8 | `audit_ui` | Auditoría de solo lectura sobre UI en selección, raíces en vivo, prefabs o escenas guardadas (bordes de Sprite, referencias, raycast invisibles, texto/layout). |
| 9 | `bake_lightmaps` | Inicia un bake asíncrono de lightmaps para la escena actual. |
| 10 | `cancel_editor_operation` | Cancela pasos futuros de preparación del editor sin revertir importaciones nativas o compilaciones ya iniciadas. |
| 11 | `cancel_test_run` | Cancela una ejecución de pruebas (`run_tests`) que esté en curso o bloqueada. |
| 12 | `cancel_ui_audit` | Cancela una auditoría de UI en curso y cierra su escena de vista previa propia. |
| 13 | `capture_editor_window` | Captura una captura de pantalla de cualquier ventana abierta del editor (`Inspector`, `Console`, `Project`, etc.). |
| 14 | `capture_game_view` | Captura una imagen actualizada de la `Game View` (lo que ve la cámara principal). |
| 15 | `capture_multiview` | Captura la escena desde múltiples ángulos de cámara temporales alrededor de un objetivo (`surround` u `orbit`). |
| 16 | `capture_scene_view` | Captura una captura de pantalla de la `Scene View` (incluyendo canvas Screen Space Overlay por defecto). |
| 17 | `capture_simulator_view` | Captura la pantalla del `Unity Device Simulator`, con opción de elegir dispositivo y dibujar el Safe Area. |
| 18 | `clear_execute_code_history` | Borra todo el historial de ejecuciones de `execute_code` de la sesión actual del editor. |
| 19 | `close_prefab_stage` | Cierra el Prefab Stage abierto actualmente, guardando cambios por defecto o descartándolos con `save=false`. |
| 20 | `configure_ui_defaults` | Reemplaza los valores predeterminados de UI del proyecto usando un JSON validado (`schema_version=1`). |
| 21 | `copy_asset` | Copia un asset a una nueva ubicación. |
| 22 | `copy_component` | Copia un componente de un `GameObject` origen al portapapeles compartido de componentes del editor. |
| 23 | `create_animation_clip` | Crea un asset `Animation Clip`. |
| 24 | `create_animator_controller` | Crea un asset `Animator Controller`. |
| 25 | `create_button` | Crea un botón de UI en Edit Mode usando las plantillas y tipografía predeterminadas del proyecto. |
| 26 | `create_canvas` | Crea un `Canvas` en Edit Mode usando la plantilla/valores predeterminados del proyecto, conservando los `EventSystem` existentes. |
| 27 | `create_game_object` | Crea un nuevo `GameObject` vacío en la escena y devuelve su `instanceId`. |
| 28 | `create_image` | Crea un elemento `Image` de UI. |
| 29 | `create_material` | Crea un nuevo material con un color especificado. |
| 30 | `create_new_scene` | Crea una nueva escena vacía. |
| 31 | `create_prefab` | Crea un prefab a partir de un `GameObject` de la escena. |
| 32 | `create_primitive` | Crea un `GameObject` primitivo (`Cube`, `Sphere`, `Capsule`, `Cylinder`, `Plane`, `Quad`). |
| 33 | `create_project_ui` | Crea un `Canvas`, botón o texto en Edit Mode usando prefabs de UI configurados o primitivos compatibles con el proyecto. |
| 34 | `create_script` | Crea un nuevo script C# con el contenido especificado. |
| 35 | `create_scriptable_object` | Crea un nuevo asset `ScriptableObject` del tipo indicado en la ruta dada. |
| 36 | `create_text` | Crea un elemento de texto en Edit Mode usando los valores predeterminados de prefab/tipografía del proyecto (prefiere `TextMeshProUGUI`). |
| 37 | `delete_asset` | Elimina un asset del proyecto. |
| 38 | `delete_game_object` | Elimina un `GameObject` de la escena. |
| 39 | `director_evaluate` | Establece el tiempo de reproducción de un `PlayableDirector` y llama a `Evaluate()` para muestrear el Timeline en el editor. |
| 40 | `duplicate_game_object` | Duplica un `GameObject` y opcionalmente renombra la copia. |
| 41 | `edit_script` | Edita o reemplaza el contenido completo de un script existente. |
| 42 | `end_ui_preview_session` | Finaliza una sesión temporal de vista previa de UI, sale de Play Mode y restaura escenas, selección y ajustes originales. |
| 43 | `enter_play_mode` | Entra en Play Mode en el editor de Unity. |
| 44 | `execute_code` | Compila y ejecuta un snippet C# en el hilo del editor (con `IFunplayCommand` o `Run()`) como respaldo para operaciones específicas del proyecto. |
| 45 | `execute_menu_item` | Ejecuta un elemento de menú del editor por su ruta completa (p. ej. `Edit/Undo`). |
| 46 | `exists` | Comprueba si existe un archivo o directorio. |
| 47 | `exit_play_mode` | Sale de Play Mode en el editor de Unity. |
| 48 | `extract_recording_frames` | Extrae de 1 a 16 fotogramas PNG de una grabación finalizada usando el decodificador de Unity. |
| 49 | `find_assets` | Busca assets en el proyecto por tipo y nombre. |
| 50 | `find_broken_references` | Escanea escenas cargadas o assets en busca de scripts `MonoBehaviour` faltantes o referencias `Object` rotas/colgantes. |
| 51 | `find_game_objects` | Busca `GameObject` por id, nombre, ruta, tag, layer o componente, devolviendo resultados estructurados. |
| 52 | `find_project_types` | Busca nombres completos y ensamblados de tipos del proyecto y de Unity sin instanciar ni ejecutar código. |
| 53 | `find_references` | Busca dependencias directas (`depends_on`) y referencias inversas (`referenced_by`) de un asset. |
| 54 | `focus_on_object` | Enfoca la cámara de la `Scene View` en un `GameObject` específico. |
| 55 | `frame_debugger_disable` | Desactiva el Frame Debugger y cierra las ventanas de Frame Debugger abiertas. |
| 56 | `frame_debugger_enable` | Activa el Frame Debugger abriendo su ventana y capturando el fotograma actual. |
| 57 | `frame_debugger_get_events` | Lista los eventos del Frame Debugger del fotograma capturado actualmente. |
| 58 | `get_active_tool` | Obtiene la herramienta de manipulación activa en el editor (`Move`, `Rotate`, `Scale`, `Rect`, `Transform`, `View`, etc.). |
| 59 | `get_animator_state` | Obtiene el estado actual en ejecución de un `Animator` (estado activo, tiempo normalizado, transiciones y parámetros). |
| 60 | `get_asset_import_settings` | Lee la configuración de importación de un asset (`TextureImporter`, `AudioImporter`, `ModelImporter`, etc.). |
| 61 | `get_build_settings` | Obtiene la configuración de compilación: escenas habilitadas, plataforma activa y scripting backend. |
| 62 | `get_camera_properties` | Obtiene todas las propiedades de una cámara (tipo, FOV, planos de recorte, fondo y culling mask). |
| 63 | `get_compilation_errors` | Obtiene los últimos errores de compilación de scripts de Unity del ciclo más reciente. |
| 64 | `get_component_properties` | Obtiene todas las propiedades serializadas de un componente, incluidos campos privados con `[SerializeField]`. |
| 65 | `get_console_logs` | Obtiene mensajes recientes de la consola de Unity (`Log`, `Warning`, `Error`) con filtros, colapso de repetidos y stack traces opcionales. |
| 66 | `get_counters` | Lee los valores actuales de contadores de renderizado y memoria (Draw Calls, Batches, Triangles, SetPass Calls, memoria GC/Gfx). |
| 67 | `get_editor_operation` | Consulta el estado de una preparación del editor por `operation_id` o `request_key` (persiste tras domain reloads). |
| 68 | `get_editor_state` | Obtiene el estado general del editor: Play Mode, pausa, compilación, actualización y tiempo desde inicio. |
| 69 | `get_execute_code_history` | Devuelve las invocaciones más recientes de `execute_code` (hasta 50) de la sesión actual del editor. |
| 70 | `get_frame_timing` | Obtiene los tiempos de fotograma CPU/GPU más recientes mediante `FrameTimingManager`. |
| 71 | `get_game_object_info` | Obtiene información completa de un `GameObject`: transform, componentes, estado activo, tag y layer. |
| 72 | `get_hierarchy` | Explora el árbol de jerarquía de la escena actual o a partir de un objeto raíz. |
| 73 | `get_layers` | Lista los 32 slots de capas (layers) con sus nombres. |
| 74 | `get_lighting_settings` | Lee la iluminación ambiental de la escena activa, skybox, niebla, `LightingSettings` y estado del bake de lightmaps. |
| 75 | `get_material_properties` | Inspecciona un material: shader, keywords habilitadas, render queue y todas las propiedades del shader con su tipo y valor. |
| 76 | `get_mesh_info` | Inspecciona una malla (`Mesh`) desde un asset o un `GameObject` (vértices, triángulos, submeshes, bounds, UVs, normales, etc.). |
| 77 | `get_object_memory` | Obtiene el uso de memoria en tiempo de ejecución de un asset o `GameObject` específico. |
| 78 | `get_object_screen_bounds` | Lee los límites en pantalla de un `RectTransform` o `Renderer` en coordenadas de renderizado e imagen. |
| 79 | `get_performance_snapshot` | Obtiene una instantánea ligera de rendimiento (tiempos de frame, memoria, escala de escena y conteos clave de renderizado). |
| 80 | `get_prefab_stage` | Obtiene información del Prefab Stage abierto actualmente (ruta del prefab, id raíz y estado dirty). |
| 81 | `get_project_settings` | Devuelve un resumen de `QualitySettings`, `PlayerSettings` y el target de build activo. |
| 82 | `get_recording_frame` | Devuelve un fotograma extraído de una grabación de vídeo como imagen MCP con metadatos de tiempo y geometría. |
| 83 | `get_reload_recovery_status` | Obtiene el último evento de recuperación tras un domain reload. |
| 84 | `get_scene_info` | Obtiene información de todas las escenas cargadas (ruta, estado dirty y jerarquía superficial de objetos raíz). |
| 85 | `get_scriptable_object` | Obtiene todas las propiedades serializadas de un asset `ScriptableObject`. |
| 86 | `get_selection` | Obtiene la selección actual en la Jerarquía (instance ids, nombres y rutas). |
| 87 | `get_tags` | Lista todas las etiquetas (`tags`) definidas en `TagManager`. |
| 88 | `get_task` | Consulta el estado y resultados de una tarea asíncrona por `task_id` (o `kind` + `request_key`). |
| 89 | `get_test_job` | Obtiene el estado y los resultados de una ejecución de pruebas iniciada con `run_tests`. |
| 90 | `get_time_scale` | Obtiene el `timeScale` actual y la información de tiempo del juego. |
| 91 | `get_tool_capabilities` | Lista las herramientas implementadas frente a las expuestas actualmente por la configuración Core/Full. |
| 92 | `get_top_memory_objects` | Lista los N objetos cargados que más memoria consumen de un tipo dado (o resumen por tipo con `All`). |
| 93 | `get_ui_audit` | Lee el estado y una página de hallazgos de una auditoría de UI (`audit_ui`). |
| 94 | `get_ui_defaults` | Lee las plantillas/valores predeterminados de UI del proyecto y conteos de fuentes Text/TMP y módulos de entrada. |
| 95 | `get_ui_preview_session` | Consulta el estado de la sesión de vista previa de UI actual o más reciente. |
| 96 | `get_undo_state` | Lee el estado actual de la pila global de Undo del editor. |
| 97 | `get_visual_coordinates` | Consulta el contrato actual de coordenadas de la `Game View` o un recibo de captura por `capture_id`. |
| 98 | `get_windows` | Lista todas las ventanas `EditorWindow` abiertas actualmente (título, tipo y foco). |
| 99 | `inspect_render_bindings` | Inspecciona enlaces de renderizado cargados (materiales, shaders, texturas, trails, capas, sorting, canvas y máscaras). |
| 100 | `inspect_ui_sprites` | Inspecciona en lote `Image` → `Sprite` → `TextureImporter` (bordes, modo Single/Multiple, atlas y GUID/local IDs). |
| 101 | `install_package` | Instala un paquete de Unity por su nombre. |
| 102 | `instantiate_prefab` | Instancia un prefab en la escena. |
| 103 | `list_components` | Lista los componentes de un `GameObject` incluyendo el `instanceId` de cada uno. |
| 104 | `list_directory` | Lista archivos y subdirectorios dentro de un directorio. |
| 105 | `list_dirty_scenes` | Lista todas las escenas cargadas que tienen cambios sin guardar (`isDirty`). |
| 106 | `list_editor_operations` | Lista los últimos 32 recibos persistentes de preparación del editor y su estado de disponibilidad actual. |
| 107 | `list_packages` | Lista todos los paquetes instalados en el proyecto. |
| 108 | `list_scenes` | Lista todas las escenas del proyecto. |
| 109 | `load_scene_additive` | Carga una escena de forma aditiva junto a las escenas ya cargadas sin descargarlas. |
| 110 | `log_message` | Imprime un mensaje en la consola de Unity. |
| 111 | `mark_recording` | Añade un marcador con nombre a la línea temporal de una grabación activa. |
| 112 | `memory_compare_snapshots` | Compara dos instantáneas ligeras de memoria (JSON) e informa la diferencia por categoría agregada. |
| 113 | `memory_list_full_snapshots` | Lista los archivos `.snap` reales de memoria en la carpeta del paquete Memory Profiler. |
| 114 | `memory_list_snapshots` | Lista las instantáneas ligeras de memoria guardadas previamente. |
| 115 | `memory_open_snapshot_in_profiler` | Abre un snapshot `.snap` real en la ventana del paquete Memory Profiler para análisis de referencias. |
| 116 | `memory_query_references` | Consulta un archivo `.snap` real para ver qué referencia a un objeto nativo o qué referencia este (sin abrir ventana). |
| 117 | `memory_query_top_objects` | Consulta un archivo `.snap` real para listar los objetos nativos más grandes (sin abrir ventana). |
| 118 | `memory_take_full_snapshot` | Captura un snapshot completo de memoria de Unity (`.snap`) para análisis detallado en Memory Profiler. |
| 119 | `memory_take_snapshot` | Toma una instantánea ligera de memoria (solo totales agregados en JSON bajo `MemoryCaptures/mcp-snapshots/`). |
| 120 | `open_prefab_stage` | Abre un asset prefab en Prefab Mode (etapa aislada) para editar su contenido directamente. |
| 121 | `open_scene` | Abre una escena existente por su ruta. |
| 122 | `particle_control` | Controla la reproducción de un `ParticleSystem` (`simulate`, `play`, `pause`, `stop`, `restart`) para inspección o capturas. |
| 123 | `paste_component_values` | Pega el componente del portapapeles compartido del editor sobre uno o varios `GameObject`. |
| 124 | `patch_script` | Aplica un parche a un script buscando y reemplazando un bloque de texto exacto. |
| 125 | `patch_serialized_reference` | Edita de forma segura una referencia `ObjectReference` en un `.asset` o `.prefab` validando SHA256 y GUID/fileID previos. |
| 126 | `physics2d_overlap_point` | Consulta de solapamiento 2D (`Physics2D.OverlapPointAll`) en un punto `(x,y)`; funciona en Edit Mode. |
| 127 | `physics_overlap` | Consulta de solapamiento 3D (`Physics.OverlapSphere` o `Physics.OverlapBox`) contra colliders de la escena; funciona en Edit Mode. |
| 128 | `physics_raycast` | Lanza un rayo 3D (`Physics.RaycastAll`) contra colliders de la escena y devuelve todos los impactos ordenados por cercanía. |
| 129 | `ping_asset` | Resalta (hace ping) un asset en la ventana `Project`. |
| 130 | `play_animator_state` | Reproduce un estado específico de un `Animator` por nombre (evaluando inmediatamente en Edit Mode). |
| 131 | `prepare_editor` | Prepara Edit o Play Mode como tarea persistente: sale de Play si hace falta, importa/compila y verifica disponibilidad. |
| 132 | `profiler_start` | Inicia una sesión de captura del Profiler y activa los contadores `ProfilerRecorder` persistentes. |
| 133 | `profiler_status` | Informa si hay una sesión del Profiler activa y cuántos contadores están activos. |
| 134 | `profiler_stop` | Detiene la sesión actual del Profiler y libera los contadores `ProfilerRecorder`. |
| 135 | `raycast_at_point` | Diagnostica qué elementos UI o de física recibirían un clic en un punto de pantalla usando `EventSystem.RaycastAll` en Play Mode. |
| 136 | `read_file` | Lee el contenido de un archivo. |
| 137 | `read_verification_evidence` | Lee un recibo de evidencia estática/checkpoint guardado y revalida sus hashes de archivos, metas, dependencias y configuración. |
| 138 | `record_game_view` | Graba un vídeo MP4 silencioso de la `Game View` renderizada en Play Mode (macOS o Windows). |
| 139 | `redo` | Ejecuta un paso de Redo en la pila global de Undo/Redo del editor. |
| 140 | `remove_package` | Elimina un paquete de Unity. |
| 141 | `remove_tag` | Elimina una etiqueta del `TagManager` (da error si sigue en uso). |
| 142 | `rename_asset` | Renombra un asset. |
| 143 | `rename_game_object` | Renombra un `GameObject`. |
| 144 | `replay_execute_code` | Vuelve a ejecutar una invocación pasada de `execute_code` por su índice en el historial. |
| 145 | `request_recompile` | Fuerza a Unity a importar cambios externos de archivos y gestiona la compilación de scripts y recuperación tras domain reload. |
| 146 | `run_tests` | Ejecuta pruebas del Unity Test Runner (`EditMode` o `PlayMode`) de forma asíncrona con filtros opcionales. |
| 147 | `save_all_scenes` | Guarda todas las escenas abiertas que tengan cambios sin guardar. |
| 148 | `save_prefab_stage` | Guarda el Prefab Stage abierto actualmente en su archivo `.prefab` sin cerrar la etapa. |
| 149 | `save_scene` | Guarda la escena actual. |
| 150 | `save_verification_evidence` | Persiste bajo `Library` un inventario estático acotado y notas de continuación con huellas de archivos, metas y dependencias. |
| 151 | `search_files` | Busca archivos por patrón de nombre en el proyecto. |
| 152 | `select_object` | Selecciona un `GameObject` en la jerarquía y el inspector. |
| 153 | `set_active` | Activa o desactiva uno o varios `GameObject`. |
| 154 | `set_active_tool` | Cambia la herramienta de manipulación activa del editor (`View`, `Move`, `Rotate`, `Scale`, `Rect`, `Transform`, `None`). |
| 155 | `set_animator_parameter` | Establece el valor de un parámetro de un `Animator` (`Float`, `Int`, `Bool`, `Trigger`). |
| 156 | `set_asset_import_settings` | Aplica ajustes de importación a un asset (`TextureImporter`, `AudioImporter`, `ModelImporter`) validando todo antes de reimportar. |
| 157 | `set_camera_culling_mask` | Configura el `cullingMask` de una cámara para mostrar u ocultar capas específicas. |
| 158 | `set_camera_projection` | Configura la proyección de una cámara a ortográfica o perspectiva con su tamaño o FOV. |
| 159 | `set_camera_settings` | Configura planos de recorte, color de fondo y `clearFlags` de una cámara. |
| 160 | `set_component_properties` | Establece múltiples propiedades serializadas de un componente (en uno o varios `GameObject`) en una sola llamada. |
| 161 | `set_component_property` | Establece una propiedad o campo serializado individual en un componente (en uno o varios `GameObject`). |
| 162 | `set_lighting_settings` | Configura la iluminación ambiental, skybox y niebla de la escena activa. |
| 163 | `set_material_property` | Establece una propiedad de shader en un material (`float`, `color`, `vector`, `texture`, `int`) y guarda el asset. |
| 164 | `set_parent` | Cambia el padre de un `GameObject` (o lo desvincula si el padre está vacío). |
| 165 | `set_prefab_properties` | Establece múltiples campos serializados en un componente dentro de un asset `.prefab` sin abrir Prefab Mode. |
| 166 | `set_prefab_property` | Establece un campo serializado individual en un componente dentro de un asset `.prefab` sin abrir Prefab Mode. |
| 167 | `set_scriptable_object_properties` | Establece una o más propiedades serializadas en un asset `ScriptableObject` y lo guarda en disco. |
| 168 | `set_selection` | Reemplaza la selección actual en la jerarquía por una lista de IDs, nombres o rutas. |
| 169 | `set_tag_and_layer` | Asigna el tag y/o layer de un `GameObject`. |
| 170 | `set_time_scale` | Establece el `Time.timeScale` del juego (p. ej. `0` pausa, `1` normal, `2` doble velocidad). |
| 171 | `set_transform` | Establece posición, rotación y/o escala en el `Transform` de uno o varios `GameObject`. |
| 172 | `show_dialog` | Muestra un cuadro de diálogo al usuario en el editor. |
| 173 | `simulate_key_combo` | Simula múltiples teclas mantenidas simultáneamente en Play Mode (p. ej. `W` + `LeftShift`). |
| 174 | `simulate_key_press` | Simula la pulsación de una tecla en Play Mode para el Input System de Unity. |
| 175 | `simulate_mouse_click` | Simula un clic del ratón en una posición de pantalla en Play Mode despachando eventos UI y de física. |
| 176 | `simulate_mouse_drag` | Simula un arrastre de ratón o toque único a través de frames reales en Play Mode con el New Input System. |
| 177 | `simulate_ui_scroll` | Envía un evento de scroll UI (`IScrollHandler`) en un punto validado de pantalla/imagen en Play Mode. |
| 178 | `start_ui_preview_session` | Inicia una sesión temporal de vista previa de un prefab o plantilla de escena en Play Mode. |
| 179 | `undo` | Ejecuta un paso de Undo en la pila global del editor. |
| 180 | `unload_scene` | Descarga (cierra) una escena cargada aditivamente por nombre o ruta. |
| 181 | `unpack_prefab` | Desempaqueta una instancia de prefab en la escena. |
| 182 | `validate_menu_item` | Verifica si existe un elemento de menú del editor sin ejecutarlo. |
| 183 | `verification_scope` | Inicia o finaliza un ámbito acotado de verificación en la escena de juego real en Play Mode. |
| 184 | `wait_for_compilation` | Fuerza el refresco de Unity y espera sin bloquear hasta que finalice la compilación de scripts. |
| 185 | `write_file` | Escribe contenido en un archivo (lo crea o lo sobrescribe). |
