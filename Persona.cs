class Persona
{
    public string Nombre { get; set; }
}
class Chofer : Persona
{
    public string Licencia { get; set; }
    public object Ruta { get; internal set; }
    public string Camion { get; internal set; }
}