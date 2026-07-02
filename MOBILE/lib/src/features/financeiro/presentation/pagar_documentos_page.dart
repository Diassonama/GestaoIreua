import 'package:flutter/material.dart';
import 'package:intl/intl.dart';

import '../../../shared/api_error.dart';
import '../../documentos/data/documento_emitido.dart';
import '../../visitantes/data/relation_option.dart';
import '../data/financeiro_repository.dart';

class PagarDocumentosPage extends StatefulWidget {
  const PagarDocumentosPage({required this.repository, super.key});

  static const routeName = '/financeiro/documentos/pagar';

  final FinanceiroRepository repository;

  @override
  State<PagarDocumentosPage> createState() => _PagarDocumentosPageState();
}

class _PagarDocumentosPageState extends State<PagarDocumentosPage> {
  late Future<void> _future;
  List<DocumentoEmitido> _documentos = [];
  List<RelationOption> _formasPagamento = [];
  int? _formaPagamentoId;
  int? _payingId;

  @override
  void initState() {
    super.initState();
    _future = _load();
  }

  Future<void> _load() async {
    final results = await Future.wait([
      widget.repository.documentosPendentes(),
      widget.repository.formasPagamento(),
    ]);
    _documentos = results[0] as List<DocumentoEmitido>;
    _formasPagamento = results[1] as List<RelationOption>;
    if (_formaPagamentoId == null && _formasPagamento.isNotEmpty) {
      _formaPagamentoId = _formasPagamento.first.id;
    }
  }

  Future<void> _reload() async {
    setState(() {
      _future = _load();
    });
  }

  Future<void> _pay(DocumentoEmitido documento) async {
    if (_formaPagamentoId == null) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Selecione a forma de pagamento.')),
      );
      return;
    }

    setState(() => _payingId = documento.id);
    try {
      await widget.repository.pagarDocumento(
        documentoId: documento.id,
        formaPagamentoId: _formaPagamentoId!,
      );
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Pagamento registado com sucesso.')),
      );
      await _reload();
    } catch (error) {
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(apiErrorMessage(error))),
      );
    } finally {
      if (mounted) setState(() => _payingId = null);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Pagamento de documentos'),
        actions: [
          IconButton(
            tooltip: 'Atualizar',
            onPressed: _reload,
            icon: const Icon(Icons.refresh),
          ),
        ],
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
    return RefreshIndicator(
      onRefresh: _reload,
      child: ListView(
        padding: const EdgeInsets.fromLTRB(16, 12, 16, 24),
        children: [
          DropdownButtonFormField<int>(
            initialValue: _formaPagamentoId,
            decoration: const InputDecoration(labelText: 'Forma de pagamento'),
            items: _formasPagamento
                .map(
                  (item) => DropdownMenuItem(
                    value: item.id,
                    child: Text(item.label),
                  ),
                )
                .toList(),
            onChanged: (value) => setState(() => _formaPagamentoId = value),
          ),
          const SizedBox(height: 12),
          if (_documentos.isEmpty)
            const Padding(
              padding: EdgeInsets.symmetric(vertical: 48),
              child: Center(child: Text('Nenhum documento pendente.')),
            )
          else
            ..._documentos.map(
              (documento) => _DocumentoPendenteCard(
                documento: documento,
                paying: _payingId == documento.id,
                onPay: () => _pay(documento),
              ),
            ),
        ],
      ),
    );
  }
}

class _DocumentoPendenteCard extends StatelessWidget {
  const _DocumentoPendenteCard({
    required this.documento,
    required this.paying,
    required this.onPay,
  });

  final DocumentoEmitido documento;
  final bool paying;
  final VoidCallback onPay;

  @override
  Widget build(BuildContext context) {
    final dateFormat = DateFormat('dd/MM/yyyy');

    return Card(
      margin: const EdgeInsets.only(bottom: 10),
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(
              documento.numeroDocumento,
              style: Theme.of(context).textTheme.titleMedium,
            ),
            const SizedBox(height: 4),
            Text(documento.templateNome),
            Text(documento.pessoaNome),
            Text(documento.comunidadeNome),
            const SizedBox(height: 8),
            Row(
              children: [
                Expanded(
                  child: Text(
                    'Emitido em ${dateFormat.format(documento.dataEmissao)}',
                  ),
                ),
                FilledButton.icon(
                  onPressed: paying ? null : onPay,
                  icon: paying
                      ? const SizedBox.square(
                          dimension: 16,
                          child: CircularProgressIndicator(strokeWidth: 2),
                        )
                      : const Icon(Icons.payments_outlined),
                  label: Text(paying ? 'A pagar...' : 'Pagar'),
                ),
              ],
            ),
          ],
        ),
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
