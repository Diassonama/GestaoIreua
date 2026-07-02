import '../../../core/api_client.dart';
import '../../documentos/data/documento_emitido.dart';
import '../../visitantes/data/relation_option.dart';

class FinanceiroRepository {
  FinanceiroRepository(this._apiClient);

  final ApiClient _apiClient;

  Future<List<DocumentoEmitido>> documentosPendentes() async {
    final response = await _apiClient.dio.get<List<dynamic>>(
      '/DocumentosEmitido/listar',
    );
    return (response.data ?? [])
        .whereType<Map<String, dynamic>>()
        .map(DocumentoEmitido.fromJson)
        .where((documento) => !documento.pago)
        .toList();
  }

  Future<List<RelationOption>> formasPagamento() async {
    final response =
        await _apiClient.dio.get<List<dynamic>>('/FormasPagamento');
    return (response.data ?? [])
        .whereType<Map<String, dynamic>>()
        .map(RelationOption.fromJson)
        .where((option) => option.id > 0)
        .toList()
      ..sort((a, b) => a.label.compareTo(b.label));
  }

  Future<void> pagarDocumento({
    required int documentoId,
    required int formaPagamentoId,
  }) async {
    await _apiClient.dio.post(
      '/Financeiro/documentos/pagar',
      data: {
        'documentoId': documentoId,
        'formaPagamentoId': formaPagamentoId,
      },
    );
  }
}
