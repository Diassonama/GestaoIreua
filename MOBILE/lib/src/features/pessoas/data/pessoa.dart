class Pessoa {
  const Pessoa({
    required this.id,
    required this.nome,
    required this.tipoPessoaId,
    required this.comunidadeId,
    required this.municipioId,
    required this.generoId,
    required this.estadoCivilId,
    required this.isActive,
    this.numeroDocumento,
    this.funcaoId,
    this.estruturaIgrejaId,
    this.bairro,
    this.rua,
    this.dataNascimento,
    this.telefone,
    this.email,
    this.formacaoAcademicaId,
    this.formacaoReligiosaId,
  });

  final int id;
  final String nome;
  final String? numeroDocumento;
  final int tipoPessoaId;
  final int? funcaoId;
  final int comunidadeId;
  final int? estruturaIgrejaId;
  final int? municipioId;
  final String? bairro;
  final String? rua;
  final DateTime? dataNascimento;
  final int generoId;
  final int estadoCivilId;
  final String? telefone;
  final String? email;
  final int? formacaoAcademicaId;
  final int? formacaoReligiosaId;
  final bool isActive;

  factory Pessoa.fromJson(Map<String, dynamic> json) {
    return Pessoa(
      id: _int(json['id']) ?? 0,
      nome: json['nome'] as String? ?? '',
      numeroDocumento: json['numeroDocumento'] as String?,
      tipoPessoaId: _int(json['tipoPessoaId']) ?? 0,
      funcaoId: _int(json['funcaoId']),
      comunidadeId: _int(json['comunidadeId']) ?? 0,
      estruturaIgrejaId: _int(json['estruturaIgrejaId']),
      municipioId: _int(json['municipioId']),
      bairro: json['bairro'] as String?,
      rua: json['rua'] as String?,
      dataNascimento: json['dataNascimento'] == null
          ? null
          : DateTime.tryParse(json['dataNascimento'].toString()),
      generoId: _int(json['generoId']) ?? 0,
      estadoCivilId: _int(json['estadoCivilId']) ?? 0,
      telefone: json['telefone'] as String?,
      email: json['email'] as String?,
      formacaoAcademicaId: _int(json['formacaoAcademicaId']),
      formacaoReligiosaId: _int(json['formacaoReligiosaId']),
      isActive: json['isActive'] as bool? ?? true,
    );
  }

  Map<String, dynamic> toPayload() {
    return {
      'nome': nome,
      'tipoPessoaId': tipoPessoaId,
      'funcaoId': funcaoId,
      'comunidadeId': comunidadeId,
      'estruturaIgrejaId': estruturaIgrejaId,
      'municipioId': municipioId,
      'bairro': bairro,
      'rua': rua,
      'numeroDocumento': numeroDocumento,
      'dataNascimento':
          dataNascimento == null ? null : _dateOnly(dataNascimento!),
      'generoId': generoId,
      'estadoCivilId': estadoCivilId,
      'telefone': telefone,
      'email': email,
      'formacaoAcademica': null,
      'formacaoReligiosa': null,
      'formacaoAcademicaId': formacaoAcademicaId,
      'formacaoReligiosaId': formacaoReligiosaId,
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
