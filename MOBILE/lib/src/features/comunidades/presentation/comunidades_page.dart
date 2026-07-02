import 'package:flutter/material.dart';

import '../../../shared/api_error.dart';
import '../data/comunidade.dart';
import '../data/comunidade_repository.dart';
import 'comunidade_form_page.dart';

class ComunidadesPage extends StatefulWidget {
  const ComunidadesPage({required this.repository, super.key});

  static const routeName = '/comunidades';

  final ComunidadeRepository repository;

  @override
  State<ComunidadesPage> createState() => _ComunidadesPageState();
}

class _ComunidadesPageState extends State<ComunidadesPage> {
  final _searchController = TextEditingController();
  late Future<void> _future;
  List<Comunidade> _comunidades = [];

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
    _comunidades = await widget.repository.listar();
  }

  Future<void> _reload() async {
    setState(() {
      _future = _load();
    });
  }

  Future<void> _openForm([Comunidade? comunidade]) async {
    await Navigator.of(context).pushNamed(
      ComunidadeFormPage.routeName,
      arguments: ComunidadeFormArgs(comunidade),
    );
    await _reload();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Comunidades'),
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
    final comunidades = query.isEmpty
        ? _comunidades
        : _comunidades
            .where(
              (item) =>
                  item.nome.toLowerCase().contains(query) ||
                  item.bairro.toLowerCase().contains(query) ||
                  (item.municipioNome ?? '').toLowerCase().contains(query),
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
          if (comunidades.isEmpty)
            const _EmptyState(text: 'Nenhuma comunidade encontrada.')
          else
            ...comunidades.map(
              (comunidade) => Card(
                margin: const EdgeInsets.only(bottom: 10),
                child: ListTile(
                  onTap: () => _openForm(comunidade),
                  leading: const Icon(Icons.church_outlined),
                  title: Text(
                    comunidade.nome,
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                  ),
                  subtitle: Text(
                    [
                      comunidade.bairro,
                      if (comunidade.municipioNome != null)
                        comunidade.municipioNome!,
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

class _EmptyState extends StatelessWidget {
  const _EmptyState({required this.text});

  final String text;

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 48),
      child: Center(child: Text(text)),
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
