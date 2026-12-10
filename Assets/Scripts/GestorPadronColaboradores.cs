using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

[System.Serializable]
public struct RegistroColaborador
{
    public string codigo;
    public string nombre;
    public string area;
    public bool activo;
}

public class GestorPadronColaboradores : MonoBehaviour
{
    [Header("Configuración del Padrón")]
    public string nombreArchivoPadron = "padron_colaboradores.csv";
    public string carpetaRedCompartidaOpcional = "";
    public bool permitirContingenciaSinPadron = true;

    public bool PadronCargado { get; private set; }
    public bool ModoContingenciaPiloto { get; private set; }
    public string RutaPadronActiva { get; private set; } = "";
    public int CantidadRegistrosValidos { get; private set; }

    public bool TieneSesionActiva { get; private set; }
    public string CodigoActivo { get; private set; } = "";
    public string NombreActivo { get; private set; } = "";
    public string AreaActiva { get; private set; } = "";
    public bool EsContingencia { get; private set; }
    public string EtiquetaReporte { get; private set; } = "";
    public string NombreParaCertificado { get; private set; } = "";

    private readonly Dictionary<string, RegistroColaborador> registrosPorCodigo = new Dictionary<string, RegistroColaborador>();

    void Awake()
    {
        CargarPadron();
    }

    public void CargarPadron()
    {
        registrosPorCodigo.Clear();
        PadronCargado = false;
        ModoContingenciaPiloto = false;
        RutaPadronActiva = "";
        CantidadRegistrosValidos = 0;

#if !UNITY_WEBGL
        string rutaSeleccionada = ResolverRutaPadron();
        if (!string.IsNullOrEmpty(rutaSeleccionada) && File.Exists(rutaSeleccionada))
        {
            RutaPadronActiva = rutaSeleccionada;
            try
            {
                string[] lineas = File.ReadAllLines(rutaSeleccionada, Encoding.UTF8);
                ParsearLineasCsv(lineas);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("No se pudo leer el padrón en '" + rutaSeleccionada + "': " + ex.Message);
                registrosPorCodigo.Clear();
            }
        }
#endif

        CantidadRegistrosValidos = registrosPorCodigo.Count;
        PadronCargado = CantidadRegistrosValidos > 0;
        ModoContingenciaPiloto = !PadronCargado && permitirContingenciaSinPadron;
    }

    private string ResolverRutaPadron()
    {
        if (string.IsNullOrWhiteSpace(nombreArchivoPadron)) return "";

        if (!string.IsNullOrWhiteSpace(carpetaRedCompartidaOpcional))
        {
            string rutaRed = Path.Combine(carpetaRedCompartidaOpcional, nombreArchivoPadron);
            if (File.Exists(rutaRed)) return rutaRed;
        }

        string rutaPersistente = Path.Combine(Application.persistentDataPath, nombreArchivoPadron);
        if (File.Exists(rutaPersistente)) return rutaPersistente;

        string rutaStreaming = Path.Combine(Application.streamingAssetsPath, nombreArchivoPadron);
        if (File.Exists(rutaStreaming)) return rutaStreaming;

        return "";
    }

    private void ParsearLineasCsv(string[] lineas)
    {
        if (lineas == null) return;

        for (int i = 0; i < lineas.Length; i++)
        {
            string linea = lineas[i];
            if (string.IsNullOrWhiteSpace(linea)) continue;

            string lineaLimpia = linea.Trim().TrimStart('\uFEFF');
            if (string.IsNullOrEmpty(lineaLimpia) || lineaLimpia.StartsWith("#")) continue;

            string[] partes = lineaLimpia.Contains(";")
                ? lineaLimpia.Split(';')
                : lineaLimpia.Split(',');

            if (partes.Length < 2) continue;

            string col0 = LimpiarTextoCampo(partes[0]).ToUpperInvariant();
            if (string.IsNullOrEmpty(col0) || col0 == "CODIGO" || col0 == "CÓDIGO") continue;

            string nombre = LimpiarTextoCampo(partes[1]);
            if (string.IsNullOrEmpty(nombre)) nombre = col0;

            string area = partes.Length >= 3 ? LimpiarTextoCampo(partes[2]) : "General";
            if (string.IsNullOrEmpty(area)) area = "General";

            bool activo = true;
            if (partes.Length >= 4)
            {
                string estadoRaw = partes[3].Trim().ToLowerInvariant();
                activo = estadoRaw == "1" || estadoRaw == "true" || estadoRaw == "si" || estadoRaw == "sí" || estadoRaw == "activo";
            }

            registrosPorCodigo[col0] = new RegistroColaborador
            {
                codigo = col0,
                nombre = nombre,
                area = area,
                activo = activo
            };
        }
    }

    private static string LimpiarTextoCampo(string texto)
    {
        if (string.IsNullOrEmpty(texto)) return "";
        return texto.Trim().Replace("|", "-").Replace(";", ",");
    }

    public static string NormalizarCodigo(string codigoIngresado)
    {
        if (string.IsNullOrWhiteSpace(codigoIngresado)) return "";
        return codigoIngresado.Trim().ToUpperInvariant().Replace("|", "-").Replace(";", ",");
    }

    public bool ValidarCodigo(string codigoIngresado, out RegistroColaborador registro, out string mensajeEstado)
    {
        registro = default;
        string limpio = NormalizarCodigo(codigoIngresado);

        if (string.IsNullOrEmpty(limpio))
        {
            mensajeEstado = "Digita tu código de colaborador (ej. EMP-0101) para iniciar.";
            return false;
        }

        if (PadronCargado)
        {
            if (!registrosPorCodigo.TryGetValue(limpio, out registro))
            {
                mensajeEstado = "Código no habilitado en el padrón (" + limpio + ").";
                return false;
            }

            if (!registro.activo)
            {
                mensajeEstado = "El código " + registro.codigo + " figura inactivo en el padrón.";
                return false;
            }

            mensajeEstado = "Colaborador verificado: " + registro.nombre + " (" + registro.codigo + ")";
            return true;
        }

        if (permitirContingenciaSinPadron)
        {
            registro = new RegistroColaborador
            {
                codigo = limpio,
                nombre = limpio,
                area = "Piloto",
                activo = true
            };
            mensajeEstado = "Modo Piloto — Sin padrón activo (" + limpio + ")";
            return true;
        }

        mensajeEstado = "Padrón no disponible y modo contingencia desactivado.";
        return false;
    }

    public bool IniciarSesionColaborador(string codigoIngresado, out string mensajeEstado)
    {
        if (!ValidarCodigo(codigoIngresado, out RegistroColaborador registro, out mensajeEstado))
        {
            LimpiarSesion();
            return false;
        }

        TieneSesionActiva = true;
        CodigoActivo = registro.codigo;
        NombreActivo = registro.nombre;
        AreaActiva = registro.area;
        EsContingencia = !PadronCargado;

        if (EsContingencia)
        {
            EtiquetaReporte = CodigoActivo + " [PILOTO]";
            NombreParaCertificado = CodigoActivo + " [PILOTO]";
        }
        else
        {
            EtiquetaReporte = CodigoActivo + " (" + NombreActivo + ")";
            NombreParaCertificado = NombreActivo + " (" + CodigoActivo + ")";
        }

        return true;
    }

    public void LimpiarSesion()
    {
        TieneSesionActiva = false;
        CodigoActivo = "";
        NombreActivo = "";
        AreaActiva = "";
        EsContingencia = false;
        EtiquetaReporte = "";
        NombreParaCertificado = "";
    }

    public string ObtenerMensajeEstadoInicial()
    {
        if (ModoContingenciaPiloto)
            return "Modo Piloto — Sin padrón activo";
        if (!PadronCargado && !permitirContingenciaSinPadron)
            return "Padrón no disponible";
        return "";
    }
}
