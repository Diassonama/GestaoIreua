import 'package:flutter/material.dart';
import 'package:intl/intl.dart';

import '../data/relation_option.dart';
import '../data/visitante.dart';
import '../data/visitante_repository.dart';
import 'visitante_form_page.dart';

class VisitantesPage extends StatefulWidget {
  const VisitantesPage({required this.repository, super.key});

  static const routeName = '/visitantes';

  final VisitanteRepository repository;

  @override
  State<VisitantesPage> createState() => _VisitantesPageState();
}

class _VisitantesPageState extends State<VisitantesPage> {
  late Future<void> _future;
  final _searchController = TextEditingController();
  List<Visitante> _visitantes = [];
  List<RelationOption> _comunidades = [];
  List<RelationOption> _estruturas = [];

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
    final results = await Future.wait([
      widget.repository.listar(),
      widget.repository.comunidades(),
      widget.repository.estruturas(),
    ]);

    _visitantes = results[0] as List<Visitante>;
    _comunidades = results[1] as List<RelationOption>;
    _estruturas = results[2] as List<RelationOption>;
  }

  Future<void> _reload() async {
    setState(() {
      _future = _load();
    });
  }

  Future<void> _openForm([Visitante? visitante]) async {
    await Navigator.of(context).pushNamed(
      VisitanteFormPage.routeName,
      arguments: VisitanteFormArgs(visitante),
    );
    await _reload();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Visitantes'),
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
        label: const Text('Novo'),
      ),
      body: FutureBuilder<void>(
        future: _future,
        builder: (context, snapshot) {
          if (snapshot.connectionState != ConnectionState.done) {
            return const Center(child: CircularProgressIndicator());
          }

          if (snapshot.hasError) {
            return _ErrorState(
              message: snapshot.error.toString(),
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
    final visitantes = query.isEmpty
        ? _visitantes
        : _visitantes
            .where(
              (item) =>
                  item.nomeCompleto.toLowerCase().contains(query) ||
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
          if (visitantes.isEmpty)
            const _EmptyState()
          else
            ...visitantes.map(
              (visitante) => _VisitanteCard(
                visitante: visitante,
                comunidade: _label(_comunidades, visitante.comunidadeId),
                estrutura: _label(_estruturas, visitante.estruturaIgrejaId),
                onTap: () => _openForm(visitante),
              ),
            ),
        ],
      ),
    );
  }

  String _label(List<RelationOption> options, int? id) {
    if (id == null) return 'Nao informada';
    return options
        .firstWhere(
          (option) => option.id == id,
          orElse: () => RelationOption(id: id, label: 'Registo $id'),
        )
        .label;
  }
}

class _VisitanteCard extends StatelessWidget {
  const _VisitanteCard({
    required this.visitante,
    required this.comunidade,
    required this.estrutura,
    required this.onTap,
  });

  final Visitante visitante;
  final String comunidade;
  final String estrutura;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final date = DateFormat('dd/MM/yyyy').format(visitante.dataVisita);

    return Card(
      margin: const EdgeInsets.only(bottom: 10),
      child: ListTile(
        onTap: onTap,
        title: Text(
          visitante.nomeCompleto,
          maxLines: 1,
          overflow: TextOverflow.ellipsis,
        ),
        subtitle: Padding(
          padding: const EdgeInsets.only(top: 4),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text('$comunidade • $estrutura'),
              Text('${visitante.telefone ?? 'Sem telefone'} • $date'),
            ],
          ),
        ),
        trailing: const Icon(Icons.chevron_right),
      ),
    );
  }
}

class _EmptyState extends StatelessWidget {
  const _EmptyState();

  @override
  Widget build(BuildContext context) {
    return const Padding(
      padding: EdgeInsets.symmetric(vertical: 48),
      child: Center(child: Text('Nenhum visitante encontrado.')),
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
