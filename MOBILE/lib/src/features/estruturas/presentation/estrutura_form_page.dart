import 'package:flutter/material.dart';

import '../../../shared/api_error.dart';
import '../../visitantes/data/relation_option.dart';
import '../data/estrutura.dart';
import '../data/estrutura_repository.dart';

class EstruturaFormArgs {
  const EstruturaFormArgs(this.estrutura);

  final Estrutura? estrutura;
}

class EstruturaFormPage extends StatefulWidget {
  const EstruturaFormPage({
    required this.repository,
    this.estrutura,
    super.key,
  });

  static const routeName = '/estruturas/form';

  final EstruturaRepository repository;
  final Estrutura? estrutura;

  @override
  State<EstruturaFormPage> createState() => _EstruturaFormPageState();
}

class _EstruturaFormPageState extends State<EstruturaFormPage> {
  final _formKey = GlobalKey<FormState>();
  final _nomeController = TextEditingController();
  final _bairroController = TextEditingController();
  final _ruaController = TextEditingController();
  final _liderController = TextEditingController();
  final _fieisController = TextEditingController();
  final _respProvincialController = TextEditingController();
  final _respMunicipalController = TextEditingController();
  final _respLocalController = TextEditingController();
  late Future<void> _future;
  List<RelationOption> _comunidades = [];
  List<RelationOption> _municipios = [];
  List<RelationOption> _tiposEstrutura = [];
  int? _comunidadeId;
  int? _municipioId;
  int? _tipoEstruturaId;
  var _saving = false;

  bool get _editing => widget.estrutura != null;

  @override
  void initState() {
    super.initState();
    final estrutura = widget.estrutura;
    if (estrutura != null) {
      _comunidadeId = estrutura.comunidadeId;
      _municipioId = estrutura.municipioId;
      _tipoEstruturaId = estrutura.tipoEstruturaId;
      _nomeController.text = estrutura.nome;
      _bairroController.text = estrutura.bairro;
      _ruaController.text = estrutura.rua ?? '';
      _liderController.text = estrutura.nomeLider ?? '';
      _fieisController.text = estrutura.numeroEstimadoFieis?.toString() ?? '';
      _respProvincialController.text = estrutura.responsavelProvincial ?? '';
      _respMunicipalController.text = estrutura.responsavelMunicipal ?? '';
      _respLocalController.text = estrutura.responsavelLocal ?? '';
    }
    _future = _loadOptions();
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

  Future<void> _loadOptions() async {
    final results = await Future.wait([
      widget.repository.comunidades(),
      widget.repository.municipios(),
      widget.repository.tiposEstrutura(),
    ]);
    _comunidades = results[0];
    _municipios = results[1];
    _tiposEstrutura = results[2];
  }

  Future<void> _save() async {
    if (!_formKey.currentState!.validate() ||
        _comunidadeId == null ||
        _municipioId == null ||
        _tipoEstruturaId == null) {
      return;
    }
    setState(() => _saving = true);
    try {
      final estrutura = Estrutura(
        id: widget.estrutura?.id ?? 0,
        comunidadeId: _comunidadeId!,
        tipoEstruturaId: _tipoEstruturaId!,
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
        await widget.repository.atualizar(estrutura);
      } else {
        await widget.repository.cadastrar(estrutura);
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
      appBar:
          AppBar(title: Text(_editing ? 'Editar estrutura' : 'Nova estrutura')),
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
              : const Icon(Icons.save_outlined),
          label: Text(_saving ? 'A guardar...' : 'Guardar'),
        ),
      ),
    );
  }

  Widget _buildForm() {
    return Form(
      key: _formKey,
      child: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          DropdownButtonFormField<int>(
            initialValue: _comunidadeId,
            decoration: const InputDecoration(labelText: 'Comunidade'),
            items: _comunidades
                .map(
                  (item) =>
                      DropdownMenuItem(value: item.id, child: Text(item.label)),
                )
                .toList(),
            onChanged: (value) => setState(() => _comunidadeId = value),
            validator: (value) =>
                value == null ? 'Selecione a comunidade.' : null,
          ),
          const SizedBox(height: 12),
          DropdownButtonFormField<int>(
            initialValue: _tipoEstruturaId,
            decoration: const InputDecoration(labelText: 'Tipo de estrutura'),
            items: _tiposEstrutura
                .map(
                  (item) =>
                      DropdownMenuItem(value: item.id, child: Text(item.label)),
                )
                .toList(),
            onChanged: (value) => setState(() => _tipoEstruturaId = value),
            validator: (value) => value == null ? 'Selecione o tipo.' : null,
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _nomeController,
            decoration: const InputDecoration(labelText: 'Nome da estrutura'),
            validator: _required,
          ),
          const SizedBox(height: 12),
          DropdownButtonFormField<int>(
            initialValue: _municipioId,
            decoration: const InputDecoration(labelText: 'Municipio'),
            items: _municipios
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
