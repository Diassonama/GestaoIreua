class Estrutura {
  const Estrutura({
    required this.id,
    required this.comunidadeId,
    required this.tipoEstruturaId,
    required this.nome,
    required this.bairro,
    required this.municipioId,
    required this.isActivo,
    this.credencial,
    this.rua,
    this.nomeLider,
    this.numeroEstimadoFieis,
    this.responsavelProvincial,
    this.responsavelMunicipal,
    this.responsavelLocal,
  });

  final int id;
  final int comunidadeId;
  final int tipoEstruturaId;
  final String nome;
  final String? credencial;
  final String bairro;
  final String? rua;
  final int municipioId;
  final String? nomeLider;
  final int? numeroEstimadoFieis;
  final String? responsavelProvincial;
  final String? responsavelMunicipal;
  final String? responsavelLocal;
  final bool isActivo;

  factory Estrutura.fromJson(Map<String, dynamic> json) {
    return Estrutura(
      id: _int(json['id']) ?? 0,
      comunidadeId: _int(json['comunidadeId']) ?? 0,
      tipoEstruturaId: _int(json['tipoEstruturaId']) ?? 0,
      nome: json['nome'] as String? ?? '',
      credencial: json['credencial'] as String?,
      bairro: json['bairro'] as String? ?? '',
      rua: json['rua'] as String?,
      municipioId: _int(json['municipioId']) ?? 0,
      nomeLider: json['nomeLider'] as String?,
      numeroEstimadoFieis: _int(json['numeroEstimadoFieis']),
      responsavelProvincial: json['responsavelProvincial'] as String?,
      responsavelMunicipal: json['responsavelMunicipal'] as String?,
      responsavelLocal: json['responsavelLocal'] as String?,
      isActivo: json['isActivo'] as bool? ?? json['isActivo'] as bool? ?? true,
    );
  }

  Map<String, dynamic> toPayload() {
    return {
      'comunidadeId': comunidadeId,
      'tipoEstruturaId': tipoEstruturaId,
      'nome': nome,
      'bairro': bairro,
      'municipioId': municipioId,
      'rua': rua,
      'nomeLider': nomeLider,
      'numeroEstimadoFieis': numeroEstimadoFieis,
      'responsavelProvincial': responsavelProvincial,
      'responsavelMunicipal': responsavelMunicipal,
      'responsavelLocal': responsavelLocal,
    };
  }

  static int? _int(Object? value) {
    if (value == null) return null;
    if (value is int) return value;
    return int.tryParse(value.toString());
  }
}
