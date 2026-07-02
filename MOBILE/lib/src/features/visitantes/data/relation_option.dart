class RelationOption {
  const RelationOption({
    required this.id,
    required this.label,
    this.parentId,
  });

  final int id;
  final String label;
  final int? parentId;

  factory RelationOption.fromJson(
    Map<String, dynamic> json, {
    bool useMunicipioName = false,
    bool useProvinciaName = false,
  }) {
    final id = _int(json['id']) ?? 0;
    final label = useMunicipioName
        ? json['municipio1'] ?? json['nome'] ?? 'Municipio $id'
        : useProvinciaName
            ? json['provincia1'] ?? json['nome'] ?? 'Provincia $id'
            : json['label'] ??
                json['nome'] ??
                json['name'] ??
                json['title'] ??
                'Registo $id';

    return RelationOption(
      id: id,
      label: label.toString(),
      parentId: _int(json['parentId'] ?? json['comunidadeId']),
    );
  }

  static int? _int(Object? value) {
    if (value == null) return null;
    if (value is int) return value;
    return int.tryParse(value.toString());
  }
}
