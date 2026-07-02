import 'package:flutter/material.dart';

import '../../../shared/api_error.dart';
import '../../visitantes/data/relation_option.dart';
import '../data/pessoa.dart';
import '../data/pessoa_repository.dart';

class PessoaFormArgs {
  const PessoaFormArgs(this.pessoa);

  final Pessoa? pessoa;
}

class PessoaFormPage extends StatefulWidget {
  const PessoaFormPage({required this.repository, this.pessoa, super.key});

  static const routeName = '/pessoas/form';

  final PessoaRepository repository;
  final Pessoa? pessoa;

  @override
  State<PessoaFormPage> createState() => _PessoaFormPageState();
}

class _PessoaFormPageState extends State<PessoaFormPage> {
  final _formKey = GlobalKey<FormState>();
  final _nomeController = TextEditingController();
  final _documentoController = TextEditingController();
  final _bairroController = TextEditingController();
  final _ruaController = TextEditingController();
  final _telefoneController = TextEditingController();
  final _emailController = TextEditingController();
  late Future<void> _future;
  List<RelationOption> _comunidades = [];
  List<RelationOption> _estruturas = [];
  List<RelationOption> _municipios = [];
  List<RelationOption> _tiposPessoa = [];
  List<RelationOption> _funcoes = [];
  List<RelationOption> _generos = [];
  List<RelationOption> _estadosCivis = [];
  List<RelationOption> _formacoesAcademicas = [];
  List<RelationOption> _formacoesReligiosas = [];
  int? _comunidadeId;
  int? _estruturaId;
  int? _municipioId;
  int? _tipoPessoaId;
  int? _funcaoId;
  int? _generoId;
  int? _estadoCivilId;
  int? _formacaoAcademicaId;
  int? _formacaoReligiosaId;
  DateTime? _dataNascimento;
  var _saving = false;

  bool get _editing => widget.pessoa != null;

  @override
  void initState() {
    super.initState();
    final pessoa = widget.pessoa;
    if (pessoa != null) {
      _nomeController.text = pessoa.nome;
      _documentoController.text = pessoa.numeroDocumento ?? '';
      _bairroController.text = pessoa.bairro ?? '';
      _ruaController.text = pessoa.rua ?? '';
      _telefoneController.text = pessoa.telefone ?? '';
      _emailController.text = pessoa.email ?? '';
      _comunidadeId = pessoa.comunidadeId;
      _estruturaId = pessoa.estruturaIgrejaId;
      _municipioId = pessoa.municipioId;
      _tipoPessoaId = pessoa.tipoPessoaId;
      _funcaoId = pessoa.funcaoId;
      _generoId = pessoa.generoId;
      _estadoCivilId = pessoa.estadoCivilId;
      _formacaoAcademicaId = pessoa.formacaoAcademicaId;
      _formacaoReligiosaId = pessoa.formacaoReligiosaId;
      _dataNascimento = pessoa.dataNascimento;
    }
    _future = _loadOptions();
  }

  @override
  void dispose() {
    _nomeController.dispose();
    _documentoController.dispose();
    _bairroController.dispose();
    _ruaController.dispose();
    _telefoneController.dispose();
    _emailController.dispose();
    super.dispose();
  }

  Future<void> _loadOptions() async {
    final results = await Future.wait([
      widget.repository.comunidades(),
      widget.repository.estruturas(),
      widget.repository.municipios(),
      widget.repository.tiposPessoa(),
      widget.repository.funcoes(),
      widget.repository.generos(),
      widget.repository.estadosCivis(),
      widget.repository.formacoesAcademicas(),
      widget.repository.formacoesReligiosas(),
    ]);
    _comunidades = results[0];
    _estruturas = results[1];
    _municipios = results[2];
    _tiposPessoa = results[3];
    _funcoes = results[4];
    _generos = results[5];
    _estadosCivis = results[6];
    _formacoesAcademicas = results[7];
    _formacoesReligiosas = results[8];
  }

  Future<void> _pickDate() async {
    final now = DateTime.now();
    final date = await showDatePicker(
      context: context,
      initialDate:
          _dataNascimento ?? DateTime(now.year - 25, now.month, now.day),
      firstDate: DateTime(1900),
      lastDate: now,
    );
    if (date != null) setState(() => _dataNascimento = date);
  }

  Future<void> _save() async {
    if (!_formKey.currentState!.validate() ||
        _tipoPessoaId == null ||
        _comunidadeId == null ||
        _generoId == null ||
        _estadoCivilId == null) {
      return;
    }

    setState(() => _saving = true);
    try {
      final pessoa = Pessoa(
        id: widget.pessoa?.id ?? 0,
        nome: _nomeController.text.trim(),
        numeroDocumento: _documentoController.text.trim(),
        tipoPessoaId: _tipoPessoaId!,
        funcaoId: _funcaoId,
        comunidadeId: _comunidadeId!,
        estruturaIgrejaId: _estruturaId,
        municipioId: _municipioId,
        bairro: _emptyToNull(_bairroController.text),
        rua: _emptyToNull(_ruaController.text),
        dataNascimento: _dataNascimento,
        generoId: _generoId!,
        estadoCivilId: _estadoCivilId!,
        telefone: _emptyToNull(_telefoneController.text),
        email: _emptyToNull(_emailController.text),
        formacaoAcademicaId: _formacaoAcademicaId,
        formacaoReligiosaId: _formacaoReligiosaId,
        isActive: true,
      );

      if (_editing) {
        await widget.repository.atualizar(pessoa);
      } else {
        await widget.repository.cadastrar(pessoa);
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
      appBar: AppBar(title: Text(_editing ? 'Editar pessoa' : 'Nova pessoa')),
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
          TextFormField(
            controller: _nomeController,
            decoration: const InputDecoration(labelText: 'Nome completo'),
            validator: _required,
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _documentoController,
            decoration: const InputDecoration(labelText: 'Numero do documento'),
            validator: _required,
          ),
          const SizedBox(height: 12),
          _dropdown('Tipo de pessoa', _tipoPessoaId, _tiposPessoa, (value) {
            setState(() => _tipoPessoaId = value);
          }),
          const SizedBox(height: 12),
          _dropdown(
            'Funcao',
            _funcaoId,
            _funcoes,
            (value) {
              setState(() => _funcaoId = value);
            },
            required: false,
          ),
          const SizedBox(height: 12),
          _dropdown('Comunidade', _comunidadeId, _comunidades, (value) {
            setState(() {
              _comunidadeId = value;
              final estruturaValida = estruturasDaComunidade.any(
                (item) => item.id == _estruturaId,
              );
              if (!estruturaValida) _estruturaId = null;
            });
          }),
          const SizedBox(height: 12),
          _dropdown(
            'Estrutura',
            _estruturaId,
            estruturasDaComunidade,
            (value) {
              setState(() => _estruturaId = value);
            },
            required: false,
          ),
          const SizedBox(height: 12),
          _dropdown(
            'Municipio',
            _municipioId,
            _municipios,
            (value) {
              setState(() => _municipioId = value);
            },
            required: false,
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _bairroController,
            decoration: const InputDecoration(labelText: 'Bairro'),
          ),
          const SizedBox(height: 12),
          TextFormField(
            controller: _ruaController,
            decoration: const InputDecoration(labelText: 'Rua'),
          ),
          const SizedBox(height: 12),
          _dropdown('Genero', _generoId, _generos, (value) {
            setState(() => _generoId = value);
          }),
          const SizedBox(height: 12),
          _dropdown('Estado civil', _estadoCivilId, _estadosCivis, (value) {
            setState(() => _estadoCivilId = value);
          }),
          const SizedBox(height: 12),
          ListTile(
            contentPadding: EdgeInsets.zero,
            title: const Text('Data de nascimento'),
            subtitle: Text(
              _dataNascimento == null
                  ? 'Nao informada'
                  : _formatDate(_dataNascimento!),
            ),
            trailing: const Icon(Icons.calendar_month_outlined),
            onTap: _pickDate,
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
          _dropdown(
            'Formacao academica',
            _formacaoAcademicaId,
            _formacoesAcademicas,
            (value) => setState(() => _formacaoAcademicaId = value),
            required: false,
          ),
          const SizedBox(height: 12),
          _dropdown(
            'Formacao religiosa',
            _formacaoReligiosaId,
            _formacoesReligiosas,
            (value) => setState(() => _formacaoReligiosaId = value),
            required: false,
          ),
        ],
      ),
    );
  }

  Widget _dropdown(
    String label,
    int? value,
    List<RelationOption> options,
    ValueChanged<int?> onChanged, {
    bool required = true,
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
      validator: required
          ? (value) => value == null ? 'Campo obrigatorio.' : null
          : null,
    );
  }

  String? _required(String? value) =>
      value == null || value.trim().isEmpty ? 'Campo obrigatorio.' : null;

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
