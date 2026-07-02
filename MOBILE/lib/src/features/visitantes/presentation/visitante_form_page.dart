import 'package:flutter/material.dart';

import '../data/relation_option.dart';
import '../data/visitante.dart';
import '../data/visitante_repository.dart';

class VisitanteFormArgs {
  const VisitanteFormArgs(this.visitante);

  final Visitante? visitante;
}

class VisitanteFormPage extends StatefulWidget {
  const VisitanteFormPage({
    required this.repository,
    this.visitante,
    super.key,
  });

  static const routeName = '/visitantes/form';

  final VisitanteRepository repository;
  final Visitante? visitante;

  @override
  State<VisitanteFormPage> createState() => _VisitanteFormPageState();
}

class _VisitanteFormPageState extends State<VisitanteFormPage> {
  final _formKey = GlobalKey<FormState>();
  final _nomeController = TextEditingController();
  final _telefoneController = TextEditingController();
  final _emailController = TextEditingController();
  final _enderecoController = TextEditingController();
  final _convidadoPorController = TextEditingController();
  final _pedidoOracaoController = TextEditingController();
  late Future<void> _future;
  List<RelationOption> _comunidades = [];
  List<RelationOption> _estruturas = [];
  int? _comunidadeId;
  int? _estruturaIgrejaId;
  DateTime _dataVisita = DateTime.now();
  String _estadoIntegracao = 'NOVO';
  var _saving = false;

  bool get _editing => widget.visitante != null;

  @override
  void initState() {
    super.initState();
    final visitante = widget.visitante;
    if (visitante != null) {
      _comunidadeId = visitante.comunidadeId;
      _estruturaIgrejaId = visitante.estruturaIgrejaId;
      _nomeController.text = visitante.nomeCompleto;
      _telefoneController.text = visitante.telefone ?? '';
      _emailController.text = visitante.email ?? '';
      _enderecoController.text = visitante.endereco ?? '';
      _convidadoPorController.text = visitante.convidadoPor ?? '';
      _pedidoOracaoController.text = visitante.pedidoOracao ?? '';
      _dataVisita = visitante.dataVisita;
      _estadoIntegracao = visitante.estadoIntegracao;
    }
    _future = _loadOptions();
  }

  @override
  void dispose() {
    _nomeController.dispose();
    _telefoneController.dispose();
    _emailController.dispose();
    _enderecoController.dispose();
    _convidadoPorController.dispose();
    _pedidoOracaoController.dispose();
    super.dispose();
  }

  Future<void> _loadOptions() async {
    final results = await Future.wait([
      widget.repository.comunidades(),
      widget.repository.estruturas(),
    ]);
    _comunidades = results[0];
    _estruturas = results[1];
  }

  Future<void> _pickDate() async {
    final date = await showDatePicker(
      context: context,
      initialDate: _dataVisita,
      firstDate: DateTime(2000),
      lastDate: DateTime(DateTime.now().year + 2),
    );
    if (date != null) setState(() => _dataVisita = date);
  }

  Future<void> _save() async {
    if (!_formKey.currentState!.validate()) return;
    if (_comunidadeId == null) return;

    setState(() => _saving = true);
    try {
      final visitante = Visitante(
        id: widget.visitante?.id ?? 0,
        comunidadeId: _comunidadeId!,
        estruturaIgrejaId: _estruturaIgrejaId,
        nomeCompleto: _nomeController.text.trim(),
        telefone: _emptyToNull(_telefoneController.text),
        email: _emptyToNull(_emailController.text),
        endereco: _emptyToNull(_enderecoController.text),
        dataVisita: _dataVisita,
        convidadoPor: _emptyToNull(_convidadoPorController.text),
        pedidoOracao: _emptyToNull(_pedidoOracaoController.text),
        estadoIntegracao: _estadoIntegracao,
      );

      if (_editing) {
        await widget.repository.atualizar(visitante);
      } else {
        await widget.repository.cadastrar(visitante);
      }

      if (mounted) Navigator.of(context).pop();
    } catch (error) {
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text(error.toString().replaceFirst('Exception: ', '')),
        ),
      );
    } finally {
      if (mounted) setState(() => _saving = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: Text(_editing ? 'Editar visitante' : 'Novo visitante'),
      ),
      body: FutureBuilder<void>(
        future: _future,
        builder: (context, snapshot) {
          if (snapshot.connectionState != ConnectionState.done) {
            return const Center(child: CircularProgressIndicator());
          }
          if (snapshot.hasError) {
            return Center(child: Text(snapshot.error.toString()));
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
    final estruturasDaComunidade = _estruturas
        .where(
          (option) =>
              _comunidadeId == null ||
              option.parentId == null ||
              option.parentId == _comunidadeId,
        )
        .toList();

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
                  (option) => DropdownMenuItem(
                    value: option.id,
                    child: Text(option.label),
                  ),
                )
                .toList(),
            onChanged: (value) {
              setState(() {
                _comunidadeId = value;
                final estruturaValida = estruturasDaComunidade.any(
                  (option) => option.id == _estruturaIgrejaId,
                );
                if (!estruturaValida) _estruturaIgrejaId = null;
              });
            },
            validator: (value) =>
                value == null ? 'Selecione a comunidade.' : null,
          ),
          const SizedBox(height: 12),
          DropdownButtonFormField<int?>(
            initialValue: _estruturaIgrejaId,
            decoration: const InputDecoration(labelText: 'Estrutura'),
            items: [
              const DropdownMenuItem<int?>(
                value: null,
                child: Text('Nenhuma'),
              ),
              ...estruturasDaComunidade.map(
                (option) => DropdownMenuItem<int?>(
                  value: option.id,
                  child: Text(option.label),
                ),
              ),
            ],
            onChanged: (value) => setState(() => _estruturaIgrejaId = value),
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _nomeController,
            decoration: const InputDecoration(labelText: 'Nome completo'),
            textCapitalization: TextCapitalization.words,
            validator: (value) => value == null || value.trim().isEmpty
                ? 'Informe o nome completo.'
                : null,
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _telefoneController,
            decoration: const InputDecoration(labelText: 'Telefone'),
            keyboardType: TextInputType.phone,
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _emailController,
            decoration: const InputDecoration(labelText: 'Email'),
            keyboardType: TextInputType.emailAddress,
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _enderecoController,
            decoration: const InputDecoration(labelText: 'Endereco'),
          ),
          const SizedBox(height: 12),
          ListTile(
            contentPadding: EdgeInsets.zero,
            title: const Text('Data da visita'),
            subtitle: Text(_formatDate(_dataVisita)),
            trailing: const Icon(Icons.calendar_month_outlined),
            onTap: _pickDate,
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _convidadoPorController,
            decoration: const InputDecoration(labelText: 'Convidado por'),
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _pedidoOracaoController,
            decoration: const InputDecoration(labelText: 'Pedido de oracao'),
            minLines: 3,
            maxLines: 5,
          ),
          const SizedBox(height: 12),
          DropdownButtonFormField<String>(
            initialValue: _estadoIntegracao,
            decoration:
                const InputDecoration(labelText: 'Estado de integracao'),
            items: const [
              DropdownMenuItem(value: 'NOVO', child: Text('Novo')),
              DropdownMenuItem(
                value: 'EM_ACOMPANHAMENTO',
                child: Text('Em acompanhamento'),
              ),
              DropdownMenuItem(value: 'INTEGRADO', child: Text('Integrado')),
            ],
            onChanged: (value) {
              if (value != null) setState(() => _estadoIntegracao = value);
            },
          ),
        ],
      ),
    );
  }

  String? _emptyToNull(String value) {
    final trimmed = value.trim();
    return trimmed.isEmpty ? null : trimmed;
  }

  String _formatDate(DateTime date) {
    final day = date.day.toString().padLeft(2, '0');
    final month = date.month.toString().padLeft(2, '0');
    return '$day/$month/${date.year}';
  }
}
