public class Catraca
{
  private string _material;
  private string _tipo;
  private int _QuantidadeDeBracos;

  public Catraca(string material, string tipo, int QuantidadeDeBracos)
  {
    _material = material;
    _tipo = tipo;
    _QuantidadeDeBracos = QuantidadeDeBracos;

  }

  public string getMaterial()
  {
    return _material;
  }

  public void setMaterial(string material)
  {
    this._material = material;
  }

  public string getTipo()
  {
    return _tipo;
  }

  public void setTipo(string tipo)
  {
    this._tipo = tipo;
  }

  public int getQuantidadeDeBracos()
  {
    return _QuantidadeDeBracos;
  }

  public void setQuantidadeDeBraco(int QuantidadeDeBracos)
  {
    this._QuantidadeDeBracos = QuantidadeDeBracos;
  }
  public void liberaracesso()
  {
    Console.WriteLine("Acesso liberado ...");
  }

  public void desbloquearacesso()
  {
    Console.WriteLine("Catraca desbloqueada");
  }

}