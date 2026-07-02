class DocumentoEmitido {
  const DocumentoEmitido({
    required this.id,
    required this.numeroDocumento,
    required this.templateNome,
    required this.pessoaNome,
    required this.comunidadeNome,
    required this.dataEmissao,
    required this.dataFim,
    required this.codigoValidacao,
    required this.pago,
    this.estruturaNome,
    this.templateId,
    this.pessoaId,
    this.comunidadeId,
    this.estruturaIgrejaId,
    this.bairro,
    this.rua,
    this.validadeMeses,
    this.assinantePrincipalId,
    this.assinanteAuxiliarId,
  });

  final int id;
  final String numeroDocumento;
  final String templateNome;
  final String pessoaNome;
  final String comunidadeNome;
  final String? estruturaNome;
  final DateTime dataEmissao;
  final DateTime dataFim;
  final String codigoValidacao;
  final bool pago;
  final int? templateId;
  final int? pessoaId;
  final int? comunidadeId;
  final int? estruturaIgrejaId;
  final String? bairro;
  final String? rua;
  final int? validadeMeses;
  final int? assinantePrincipalId;
  final int? assinanteAuxiliarId;

  factory DocumentoEmitido.fromJson(Map<String, dynamic> json) {
    return DocumentoEmitido(
      id: _int(json['id']) ?? 0,
      numeroDocumento: json['numeroDocumento'] as String? ?? '',
      templateNome: (json['templateNome'] as String?) ??
          (json['tipoDocumento'] as String?) ??
          '',
      pessoaNome: json['pessoaNome'] as String? ?? '',
      comunidadeNome: json['comunidadeNome'] as String? ?? '',
      estruturaNome: json['estruturaNome'] as String?,
      dataEmissao: DateTime.parse(json['dataEmissao'].toString()),
      dataFim: DateTime.parse(json['dataFim'].toString()),
      codigoValidacao: json['codigoValidacao'].toString(),
      pago: json['pago'] as bool? ?? false,
      templateId: _int(json['templateId']),
      pessoaId: _int(json['pessoaId']),
      comunidadeId: _int(json['comunidadeId']),
      estruturaIgrejaId: _int(json['estruturaIgrejaId']),
      bairro: json['bairro'] as String?,
      rua: json['rua'] as String?,
      validadeMeses: _int(json['validadeMeses']),
      assinantePrincipalId: _int(json['assinantePrincipalId']),
      assinanteAuxiliarId: _int(json['assinanteAuxiliarId']),
    );
  }

  static int? _int(Object? value) {
    if (value == null) return null;
    if (value is int) return value;
    return int.tryParse(value.toString());
  }
}
