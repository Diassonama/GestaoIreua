class Visitante {
  const Visitante({
    required this.id,
    required this.comunidadeId,
    required this.nomeCompleto,
    required this.dataVisita,
    required this.estadoIntegracao,
    this.estruturaIgrejaId,
    this.telefone,
    this.email,
    this.endereco,
    this.convidadoPor,
    this.pedidoOracao,
    this.dataRegisto,
  });

  final int id;
  final int comunidadeId;
  final int? estruturaIgrejaId;
  final String nomeCompleto;
  final String? telefone;
  final String? email;
  final String? endereco;
  final DateTime dataVisita;
  final String? convidadoPor;
  final String? pedidoOracao;
  final String estadoIntegracao;
  final DateTime? dataRegisto;

  factory Visitante.fromJson(Map<String, dynamic> json) {
    return Visitante(
      id: _int(json['id']) ?? 0,
      comunidadeId: _int(json['comunidadeId']) ?? 0,
      estruturaIgrejaId: _int(json['estruturaIgrejaId']),
      nomeCompleto: json['nomeCompleto'] as String? ?? '',
      telefone: json['telefone'] as String?,
      email: json['email'] as String?,
      endereco: json['endereco'] as String?,
      dataVisita: DateTime.parse(json['dataVisita'].toString()),
      convidadoPor: json['convidadoPor'] as String?,
      pedidoOracao: json['pedidoOracao'] as String?,
      estadoIntegracao: json['estadoIntegracao'] as String? ?? 'NOVO',
      dataRegisto: json['dataRegisto'] == null
          ? null
          : DateTime.tryParse(json['dataRegisto'].toString()),
    );
  }

  Map<String, dynamic> toPayload() {
    return {
      'comunidadeId': comunidadeId,
      'estruturaIgrejaId': estruturaIgrejaId,
      'nomeCompleto': nomeCompleto,
      'dataVisita': _dateOnly(dataVisita),
      'estadoIntegracao': estadoIntegracao,
      'telefone': telefone,
      'email': email,
      'endereco': endereco,
      'convidadoPor': convidadoPor,
      'pedidoOracao': pedidoOracao,
    };
  }

  static int? _int(Object? value) {
    if (value == null) return null;
    if (value is int) return value;
    return int.tryParse(value.toString());
  }

  static String _dateOnly(DateTime date) {
    final month = date.month.toString().padLeft(2, '0');
    final day = date.day.toString().padLeft(2, '0');
    return '${date.year}-$month-$day';
  }
}
