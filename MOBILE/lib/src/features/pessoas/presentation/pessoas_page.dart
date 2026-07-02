import 'package:flutter/material.dart';

import '../../../shared/api_error.dart';
import '../data/pessoa.dart';
import '../data/pessoa_repository.dart';
import 'pessoa_form_page.dart';

class PessoasPage extends StatefulWidget {
  const PessoasPage({required this.repository, super.key});

  static const routeName = '/pessoas';

  final PessoaRepository repository;

  @override
  State<PessoasPage> createState() => _PessoasPageState();
}

class _PessoasPageState extends State<PessoasPage> {
  final _searchController = TextEditingController();
  late Future<void> _future;
  List<Pessoa> _pessoas = [];

  @override
  void initState() {
    super.initState();
    _future = _load();
  }

  @override
  void dispose() {
    _searchController.dispose();
    super.dispose();
  }

  Future<void> _load() async {
    _pessoas = await widget.repository.listar();
  }

  Future<void> _reload() async {
    setState(() {
      _future = _load();
    });
  }

  Future<void> _openForm([Pessoa? pessoa]) async {
    await Navigator.of(context).pushNamed(
      PessoaFormPage.routeName,
      arguments: PessoaFormArgs(pessoa),
    );
    await _reload();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Pessoas'),
        actions: [
          IconButton(
            tooltip: 'Atualizar',
            onPressed: _reload,
            icon: const Icon(Icons.refresh),
          ),
        ],
      ),
      floatingActionButton: FloatingActionButton.extended(
        onPressed: () => _openForm(),
        icon: const Icon(Icons.add),
        label: const Text('Nova'),
      ),
      body: FutureBuilder<void>(
        future: _future,
        builder: (context, snapshot) {
          if (snapshot.connectionState != ConnectionState.done) {
            return const Center(child: CircularProgressIndicator());
          }
          if (snapshot.hasError) {
            return _ErrorState(
              message: apiErrorMessage(snapshot.error!),
              onRetry: _reload,
            );
          }
          return _buildList();
        },
      ),
    );
  }

  Widget _buildList() {
    final query = _searchController.text.trim().toLowerCase();
    final pessoas = query.isEmpty
        ? _pessoas
        : _pessoas
            .where(
              (item) =>
                  item.nome.toLowerCase().contains(query) ||
                  (item.numeroDocumento ?? '').toLowerCase().contains(query) ||
                  (item.telefone ?? '').toLowerCase().contains(query),
            )
            .toList();

    return RefreshIndicator(
      onRefresh: _reload,
      child: ListView(
        padding: const EdgeInsets.fromLTRB(16, 12, 16, 96),
        children: [
          TextField(
            controller: _searchController,
            decoration: const InputDecoration(
              labelText: 'Pesquisar',
              prefixIcon: Icon(Icons.search),
            ),
            onChanged: (_) => setState(() {}),
          ),
          const SizedBox(height: 12),
          if (pessoas.isEmpty)
            const Padding(
              padding: EdgeInsets.symmetric(vertical: 48),
              child: Center(child: Text('Nenhuma pessoa encontrada.')),
            )
          else
            ...pessoas.map(
              (pessoa) => Card(
                margin: const EdgeInsets.only(bottom: 10),
                child: ListTile(
                  onTap: () => _openForm(pessoa),
                  leading: const Icon(Icons.people_outline),
                  title: Text(
                    pessoa.nome,
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                  ),
                  subtitle: Text(
                    [
                      pessoa.numeroDocumento ?? 'Sem documento',
                      if (pessoa.telefone != null) pessoa.telefone!,
                    ].join(' • '),
                  ),
                  trailing: const Icon(Icons.chevron_right),
                ),
              ),
            ),
        ],
      ),
    );
  }
}

class _ErrorState extends StatelessWidget {
  const _ErrorState({required this.message, required this.onRetry});

  final String message;
  final VoidCallback onRetry;

  @override
  Widget build(BuildContext context) {
    return Center(
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Text(message, textAlign: TextAlign.center),
            const SizedBox(height: 12),
            OutlinedButton.icon(
              onPressed: onRetry,
              icon: const Icon(Icons.refresh),
              label: const Text('Tentar novamente'),
            ),
          ],
        ),
      ),
    );
  }
}
