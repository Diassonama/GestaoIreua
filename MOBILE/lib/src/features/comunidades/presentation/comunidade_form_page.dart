import 'package:flutter/material.dart';

import '../../../shared/api_error.dart';
import '../../visitantes/data/relation_option.dart';
import '../data/comunidade.dart';
import '../data/comunidade_repository.dart';

class ComunidadeFormArgs {
  const ComunidadeFormArgs(this.comunidade);

  final Comunidade? comunidade;
}

class ComunidadeFormPage extends StatefulWidget {
  const ComunidadeFormPage({
    required this.repository,
    this.comunidade,
    super.key,
  });

  static const routeName = '/comunidades/form';

  final ComunidadeRepository repository;
  final Comunidade? comunidade;

  @override
  State<ComunidadeFormPage> createState() => _ComunidadeFormPageState();
}

class _ComunidadeFormPageState extends State<ComunidadeFormPage> {
  final _formKey = GlobalKey<FormState>();
  final _nomeController = TextEditingController();
  final _bairroController = TextEditingController();
  final _ruaController = TextEditingController();
  final _liderController = TextEditingController();
  final _fieisController = TextEditingController();
  final _respProvincialController = TextEditingController();
  final _respMunicipalController = TextEditingController();
  final _respLocalController = TextEditingController();
  late Future<List<RelationOption>> _future;
  int? _municipioId;
  var _saving = false;

  bool get _editing => widget.comunidade != null;

  @override
  void initState() {
    super.initState();
    final comunidade = widget.comunidade;
    if (comunidade != null) {
      _nomeController.text = comunidade.nome;
      _bairroController.text = comunidade.bairro;
      _ruaController.text = comunidade.rua ?? '';
      _liderController.text = comunidade.nomeLider ?? '';
      _fieisController.text = comunidade.numeroEstimadoFieis?.toString() ?? '';
      _respProvincialController.text = comunidade.responsavelProvincial ?? '';
      _respMunicipalController.text = comunidade.responsavelMunicipal ?? '';
      _respLocalController.text = comunidade.responsavelLocal ?? '';
      _municipioId = comunidade.municipioId;
    }
    _future = widget.repository.municipios();
  }

  @override
  void dispose() {
    _nomeController.dispose();
    _bairroController.dispose();
    _ruaController.dispose();
    _liderController.dispose();
    _fieisController.dispose();
    _respProvincialController.dispose();
    _respMunicipalController.dispose();
    _respLocalController.dispose();
    super.dispose();
  }

  Future<void> _save() async {
    if (!_formKey.currentState!.validate() || _municipioId == null) return;
    setState(() => _saving = true);
    try {
      final comunidade = Comunidade(
        id: widget.comunidade?.id ?? 0,
        nome: _nomeController.text.trim(),
        bairro: _bairroController.text.trim(),
        municipioId: _municipioId!,
        rua: _emptyToNull(_ruaController.text),
        nomeLider: _emptyToNull(_liderController.text),
        numeroEstimadoFieis: int.tryParse(_fieisController.text.trim()),
        responsavelProvincial: _emptyToNull(_respProvincialController.text),
        responsavelMunicipal: _emptyToNull(_respMunicipalController.text),
        responsavelLocal: _emptyToNull(_respLocalController.text),
        isActivo: true,
      );
      if (_editing) {
        await widget.repository.atualizar(comunidade);
      } else {
        await widget.repository.cadastrar(comunidade);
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
        title: Text(_editing ? 'Editar comunidade' : 'Nova comunidade'),
      ),
      body: FutureBuilder<List<RelationOption>>(
        future: _future,
        builder: (context, snapshot) {
          if (snapshot.connectionState != ConnectionState.done) {
            return const Center(child: CircularProgressIndicator());
          }
          if (snapshot.hasError) {
            return Center(child: Text(apiErrorMessage(snapshot.error!)));
          }
          return _buildForm(snapshot.data ?? []);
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
              : const Icon(Icons.save_outlined),
          label: Text(_saving ? 'A guardar...' : 'Guardar'),
        ),
      ),
    );
  }

  Widget _buildForm(List<RelationOption> municipios) {
    return Form(
      key: _formKey,
      child: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          TextFormField(
            controller: _nomeController,
            decoration: const InputDecoration(labelText: 'Nome da comunidade'),
            validator: _required,
          ),
          const SizedBox(height: 12),
          DropdownButtonFormField<int>(
            initialValue: _municipioId,
            decoration: const InputDecoration(labelText: 'Municipio'),
            items: municipios
                .map(
                  (item) =>
                      DropdownMenuItem(value: item.id, child: Text(item.label)),
                )
                .toList(),
            onChanged: (value) => setState(() => _municipioId = value),
            validator: (value) =>
                value == null ? 'Selecione o municipio.' : null,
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
            controller: _liderController,
            decoration: const InputDecoration(labelText: 'Nome do lider'),
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _fieisController,
            decoration:
                const InputDecoration(labelText: 'Numero estimado de fieis'),
            keyboardType: TextInputType.number,
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _respProvincialController,
            decoration:
                const InputDecoration(labelText: 'Responsavel provincial'),
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _respMunicipalController,
            decoration:
                const InputDecoration(labelText: 'Responsavel municipal'),
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _respLocalController,
            decoration: const InputDecoration(labelText: 'Responsavel local'),
          ),
        ],
      ),
    );
  }

  String? _required(String? value) =>
      value == null || value.trim().isEmpty ? 'Campo obrigatorio.' : null;

  String? _emptyToNull(String value) {
    final trimmed = value.trim();
    return trimmed.isEmpty ? null : trimmed;
  }
}
