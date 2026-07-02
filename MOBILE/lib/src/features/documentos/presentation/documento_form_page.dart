import 'package:flutter/material.dart';

import '../../../shared/api_error.dart';
import '../../visitantes/data/relation_option.dart';
import '../data/documento_emitido.dart';
import '../data/documento_repository.dart';

class DocumentoFormArgs {
  const DocumentoFormArgs(this.documento);

  final DocumentoEmitido? documento;
}

class DocumentoFormPage extends StatefulWidget {
  const DocumentoFormPage({
    required this.repository,
    this.documento,
    super.key,
  });

  static const routeName = '/documentos/form';

  final DocumentoRepository repository;
  final DocumentoEmitido? documento;

  @override
  State<DocumentoFormPage> createState() => _DocumentoFormPageState();
}

class _DocumentoFormPageState extends State<DocumentoFormPage> {
  final _formKey = GlobalKey<FormState>();
  final _bairroController = TextEditingController();
  final _ruaController = TextEditingController();
  final _validadeController = TextEditingController(text: '12');
  late Future<void> _future;
  List<RelationOption> _templates = [];
  List<RelationOption> _pessoas = [];
  List<RelationOption> _comunidades = [];
  List<RelationOption> _estruturas = [];
  List<RelationOption> _assinantes = [];
  int? _templateId;
  int? _pessoaId;
  int? _comunidadeId;
  int? _estruturaId;
  int? _assinantePrincipalId;
  int? _assinanteAuxiliarId;
  var _saving = false;

  bool get _editing => widget.documento != null;

  @override
  void initState() {
    super.initState();
    _future = _loadOptions();
  }

  @override
  void dispose() {
    _bairroController.dispose();
    _ruaController.dispose();
    _validadeController.dispose();
    super.dispose();
  }

  Future<void> _loadOptions() async {
    final documentoId = widget.documento?.id;
    final results = await Future.wait([
      widget.repository.templates(),
      widget.repository.pessoas(),
      widget.repository.comunidades(),
      widget.repository.estruturas(),
      widget.repository.assinantes(),
      if (documentoId != null) widget.repository.obter(documentoId),
    ]);
    _templates = results[0] as List<RelationOption>;
    _pessoas = results[1] as List<RelationOption>;
    _comunidades = results[2] as List<RelationOption>;
    _estruturas = results[3] as List<RelationOption>;
    _assinantes = results[4] as List<RelationOption>;
    if (documentoId != null) {
      final documento = results[5] as DocumentoEmitido;
      _templateId = documento.templateId;
      _pessoaId = documento.pessoaId;
      _comunidadeId = documento.comunidadeId;
      _estruturaId = documento.estruturaIgrejaId;
      _bairroController.text = documento.bairro ?? '';
      _ruaController.text = documento.rua ?? '';
      _validadeController.text = documento.validadeMeses?.toString() ?? '12';
      _assinantePrincipalId = documento.assinantePrincipalId;
      _assinanteAuxiliarId = documento.assinanteAuxiliarId;
    }
  }

  Future<void> _save() async {
    if (!_formKey.currentState!.validate() ||
        _templateId == null ||
        _pessoaId == null ||
        _comunidadeId == null ||
        _assinantePrincipalId == null) {
      return;
    }

    setState(() => _saving = true);
    try {
      final payload = {
        'templateId': _templateId,
        'pessoaId': _pessoaId,
        'comunidadeId': _comunidadeId,
        'estruturaIgrejaId': _estruturaId,
        'bairro': _bairroController.text.trim(),
        'rua': _emptyToNull(_ruaController.text),
        'validadeMeses': int.tryParse(_validadeController.text.trim()) ?? 12,
        'assinantePrincipalId': _assinantePrincipalId,
        'assinanteAuxiliarId': _assinanteAuxiliarId,
      };
      if (_editing) {
        await widget.repository.atualizar(widget.documento!.id, payload);
      } else {
        await widget.repository.emitir(payload);
      }
      if (mounted) Navigator.of(context).pop();
    } catch (error) {
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(apiErrorMessage(error))),
      );
    } finally {
      if (mounted) setState(() => _saving = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: Text(_editing ? 'Editar documento' : 'Emitir documento'),
      ),
      body: FutureBuilder<void>(
        future: _future,
        builder: (context, snapshot) {
          if (snapshot.connectionState != ConnectionState.done) {
            return const Center(child: CircularProgressIndicator());
          }
          if (snapshot.hasError) {
            return Center(child: Text(apiErrorMessage(snapshot.error!)));
          }
          return _buildForm();
        },
      ),
      bottomNavigationBar: SafeArea(
        minimum: const EdgeInsets.all(16),
        child: FilledButton.icon(
          onPressed: _saving ? null : _save,
          icon: _saving
              ? const SizedBox.square(
                  dimension: 18,
                  child: CircularProgressIndicator(strokeWidth: 2),
                )
              : const Icon(Icons.description_outlined),
          label: Text(
            _saving
                ? _editing
                    ? 'A guardar...'
                    : 'A emitir...'
                : _editing
                    ? 'Guardar'
                    : 'Emitir',
          ),
        ),
      ),
    );
  }

  Widget _buildForm() {
    final estruturasDaComunidade = _estruturas
        .where(
          (item) =>
              _comunidadeId == null ||
              item.parentId == null ||
              item.parentId == _comunidadeId,
        )
        .toList();

    return Form(
      key: _formKey,
      child: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          _dropdown(
            label: 'Template',
            value: _templateId,
            options: _templates,
            onChanged: _editing
                ? null
                : (value) => setState(() => _templateId = value),
          ),
          const SizedBox(height: 12),
          _dropdown(
            label: 'Pessoa',
            value: _pessoaId,
            options: _pessoas,
            onChanged: (value) => setState(() => _pessoaId = value),
          ),
          const SizedBox(height: 12),
          _dropdown(
            label: 'Comunidade',
            value: _comunidadeId,
            options: _comunidades,
            onChanged: (value) {
              setState(() {
                _comunidadeId = value;
                final estruturaValida = estruturasDaComunidade.any(
                  (item) => item.id == _estruturaId,
                );
                if (!estruturaValida) _estruturaId = null;
              });
            },
          ),
          const SizedBox(height: 12),
          DropdownButtonFormField<int?>(
            initialValue: _estruturaId,
            decoration: const InputDecoration(labelText: 'Estrutura'),
            items: [
              const DropdownMenuItem<int?>(
                value: null,
                child: Text('Nenhuma'),
              ),
              ...estruturasDaComunidade.map(
                (item) => DropdownMenuItem<int?>(
                  value: item.id,
                  child: Text(item.label),
                ),
              ),
            ],
            onChanged: (value) => setState(() => _estruturaId = value),
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _bairroController,
            decoration: const InputDecoration(labelText: 'Bairro'),
            validator: _required,
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _ruaController,
            decoration: const InputDecoration(labelText: 'Rua'),
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _validadeController,
            decoration: const InputDecoration(labelText: 'Validade em meses'),
            keyboardType: TextInputType.number,
            validator: _required,
          ),
          const SizedBox(height: 12),
          _dropdown(
            label: 'Assinante principal',
            value: _assinantePrincipalId,
            options: _assinantes,
            onChanged: (value) => setState(() => _assinantePrincipalId = value),
          ),
          const SizedBox(height: 12),
          DropdownButtonFormField<int?>(
            initialValue: _assinanteAuxiliarId,
            decoration: const InputDecoration(labelText: 'Assinante auxiliar'),
            items: [
              const DropdownMenuItem<int?>(
                value: null,
                child: Text('Nenhum'),
              ),
              ..._assinantes.map(
                (item) => DropdownMenuItem<int?>(
                  value: item.id,
                  child: Text(item.label),
                ),
              ),
            ],
            onChanged: (value) => setState(() => _assinanteAuxiliarId = value),
          ),
        ],
      ),
    );
  }

  Widget _dropdown({
    required String label,
    required int? value,
    required List<RelationOption> options,
    required ValueChanged<int?>? onChanged,
  }) {
    return DropdownButtonFormField<int>(
      initialValue: value,
      decoration: InputDecoration(labelText: label),
      items: options
          .map(
            (item) => DropdownMenuItem(
              value: item.id,
              child: Text(item.label),
            ),
          )
          .toList(),
      onChanged: onChanged,
      validator: (value) => value == null ? 'Campo obrigatorio.' : null,
    );
  }

  String? _required(String? value) =>
      value == null || value.trim().isEmpty ? 'Campo obrigatorio.' : null;

  String? _emptyToNull(String value) {
    final trimmed = value.trim();
    return trimmed.isEmpty ? null : trimmed;
  }
}
