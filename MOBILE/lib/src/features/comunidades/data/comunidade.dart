class Comunidade {
  const Comunidade({
    required this.id,
    required this.nome,
    required this.bairro,
    required this.municipioId,
    required this.isActivo,
    this.municipioNome,
    this.provinciaNome,
    this.rua,
    this.nomeLider,
    this.numeroEstimadoFieis,
    this.responsavelProvincial,
    this.responsavelMunicipal,
    this.responsavelLocal,
  });

  final int id;
  final String nome;
  final String bairro;
  final int municipioId;
  final String? municipioNome;
  final String? provinciaNome;
  final String? rua;
  final String? nomeLider;
  final int? numeroEstimadoFieis;
  final String? responsavelProvincial;
  final String? responsavelMunicipal;
  final String? responsavelLocal;
  final bool isActivo;

  factory Comunidade.fromJson(Map<String, dynamic> json) {
    return Comunidade(
      id: _int(json['id']) ?? 0,
      nome: json['nome'] as String? ?? '',
      bairro: json['bairro'] as String? ?? '',
      municipioId: _int(json['municipioId']) ?? 0,
      municipioNome:
          json['municipioNome'] as String? ?? json['municipio'] as String?,
      provinciaNome:
          json['provinciaNome'] as String? ?? json['provincia'] as String?,
      rua: json['rua'] as String?,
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
