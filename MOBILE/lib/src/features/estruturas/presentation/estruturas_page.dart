import 'package:flutter/material.dart';

import '../../../shared/api_error.dart';
import '../data/estrutura.dart';
import '../data/estrutura_repository.dart';
import 'estrutura_form_page.dart';

class EstruturasPage extends StatefulWidget {
  const EstruturasPage({required this.repository, super.key});

  static const routeName = '/estruturas';

  final EstruturaRepository repository;

  @override
  State<EstruturasPage> createState() => _EstruturasPageState();
}

class _EstruturasPageState extends State<EstruturasPage> {
  final _searchController = TextEditingController();
  late Future<void> _future;
  List<Estrutura> _estruturas = [];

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
    _estruturas = await widget.repository.listar();
  }

  Future<void> _reload() async {
    setState(() {
      _future = _load();
    });
  }

  Future<void> _openForm([Estrutura? estrutura]) async {
    await Navigator.of(context).pushNamed(
      EstruturaFormPage.routeName,
      arguments: EstruturaFormArgs(estrutura),
    );
    await _reload();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Estruturas'),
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
    final estruturas = query.isEmpty
        ? _estruturas
        : _estruturas
            .where(
              (item) =>
                  item.nome.toLowerCase().contains(query) ||
                  item.bairro.toLowerCase().contains(query) ||
                  (item.credencial ?? '').toLowerCase().contains(query),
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
          if (estruturas.isEmpty)
            const Padding(
              padding: EdgeInsets.symmetric(vertical: 48),
              child: Center(child: Text('Nenhuma estrutura encontrada.')),
            )
          else
            ...estruturas.map(
              (estrutura) => Card(
                margin: const EdgeInsets.only(bottom: 10),
                child: ListTile(
                  onTap: () => _openForm(estrutura),
                  leading: const Icon(Icons.account_tree_outlined),
                  title: Text(
                    estrutura.nome,
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                  ),
                  subtitle: Text(
                    [
                      estrutura.bairro,
                      if (estrutura.credencial != null) estrutura.credencial!,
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
