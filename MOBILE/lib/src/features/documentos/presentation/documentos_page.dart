import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'package:url_launcher/link.dart';

import '../../../shared/api_error.dart';
import '../data/documento_emitido.dart';
import '../data/documento_repository.dart';
import 'documento_form_page.dart';

class DocumentosPage extends StatefulWidget {
  const DocumentosPage({required this.repository, super.key});

  static const routeName = '/documentos';

  final DocumentoRepository repository;

  @override
  State<DocumentosPage> createState() => _DocumentosPageState();
}

class _DocumentosPageState extends State<DocumentosPage> {
  final _searchController = TextEditingController();
  late Future<void> _future;
  List<DocumentoEmitido> _documentos = [];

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
    _documentos = await widget.repository.listar();
  }

  Future<void> _reload() async {
    setState(() {
      _future = _load();
    });
  }

  void _showPendingPaymentMessage() {
    ScaffoldMessenger.of(context).showSnackBar(
      const SnackBar(
        content: Text('Registe o pagamento antes de abrir o PDF.'),
      ),
    );
  }

  Uri? _pdfUri(DocumentoEmitido documento) {
    if (!documento.pago) {
      return null;
    }
    return widget.repository.pdfPublicoUrl(documento);
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Documentos'),
        actions: [
          IconButton(
            tooltip: 'Atualizar',
            onPressed: _reload,
            icon: const Icon(Icons.refresh),
          ),
        ],
      ),
      floatingActionButton: FloatingActionButton.extended(
        onPressed: () async {
          await Navigator.of(context).pushNamed(DocumentoFormPage.routeName);
          await _reload();
        },
        icon: const Icon(Icons.add),
        label: const Text('Emitir'),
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
    final documentos = query.isEmpty
        ? _documentos
        : _documentos
            .where(
              (item) =>
                  item.numeroDocumento.toLowerCase().contains(query) ||
                  item.pessoaNome.toLowerCase().contains(query) ||
                  item.templateNome.toLowerCase().contains(query),
            )
            .toList();

    return RefreshIndicator(
      onRefresh: _reload,
      child: ListView(
        padding: const EdgeInsets.fromLTRB(16, 12, 16, 24),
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
          if (documentos.isEmpty)
            const Padding(
              padding: EdgeInsets.symmetric(vertical: 48),
              child: Center(child: Text('Nenhum documento encontrado.')),
            )
          else
            ...documentos.map(
              (documento) => _DocumentoCard(
                documento: documento,
                pdfUri: _pdfUri(documento),
                onPendingPdf: _showPendingPaymentMessage,
                onEdit: () async {
                  await Navigator.of(context).pushNamed(
                    DocumentoFormPage.routeName,
                    arguments: DocumentoFormArgs(documento),
                  );
                  await _reload();
                },
              ),
            ),
        ],
      ),
    );
  }
}

class _DocumentoCard extends StatelessWidget {
  const _DocumentoCard({
    required this.documento,
    required this.pdfUri,
    required this.onPendingPdf,
    required this.onEdit,
  });

  final DocumentoEmitido documento;
  final Uri? pdfUri;
  final VoidCallback onPendingPdf;
  final VoidCallback onEdit;

  @override
  Widget build(BuildContext context) {
    final dateFormat = DateFormat('dd/MM/yyyy');
    final colors = Theme.of(context).colorScheme;

    return Card(
      margin: const EdgeInsets.only(bottom: 10),
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Expanded(
                  child: Text(
                    documento.numeroDocumento,
                    style: Theme.of(context).textTheme.titleMedium,
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                  ),
                ),
                Chip(
                  label: Text(documento.pago ? 'Pago' : 'Pendente'),
                  visualDensity: VisualDensity.compact,
                  backgroundColor: documento.pago
                      ? colors.primaryContainer
                      : colors.errorContainer,
                ),
              ],
            ),
            const SizedBox(height: 4),
            Text(documento.templateNome),
            Text(documento.pessoaNome),
            const SizedBox(height: 4),
            Text(
              '${documento.comunidadeNome}${documento.estruturaNome == null ? '' : ' • ${documento.estruturaNome}'}',
              maxLines: 2,
              overflow: TextOverflow.ellipsis,
            ),
            const SizedBox(height: 8),
            Row(
              children: [
                Expanded(
                  child: Text(
                    'Emissao: ${dateFormat.format(documento.dataEmissao)}',
                  ),
                ),
                if (!documento.pago)
                  TextButton.icon(
                    onPressed: onEdit,
                    icon: const Icon(Icons.edit_outlined),
                    label: const Text('Editar'),
                  ),
                Link(
                  uri: pdfUri,
                  target: LinkTarget.blank,
                  builder: (context, followLink) => TextButton.icon(
                    onPressed: documento.pago ? followLink : onPendingPdf,
                    icon: const Icon(Icons.picture_as_pdf_outlined),
                    label: const Text('PDF'),
                  ),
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
