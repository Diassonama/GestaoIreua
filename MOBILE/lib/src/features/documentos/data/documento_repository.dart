import '../../../core/api_client.dart';
import '../../../core/app_config.dart';
import '../../visitantes/data/relation_option.dart';
import 'documento_emitido.dart';

class DocumentoRepository {
  DocumentoRepository(this._apiClient);

  final ApiClient _apiClient;

  Future<List<DocumentoEmitido>> listar() async {
    final response =
        await _apiClient.dio.get<List<dynamic>>('/DocumentosEmitido/listar');
    return (response.data ?? [])
        .whereType<Map<String, dynamic>>()
        .map(DocumentoEmitido.fromJson)
        .toList();
  }

  Future<void> emitir(Map<String, dynamic> payload) async {
    await _apiClient.dio.post('/DocumentosEmitido/emitir', data: payload);
  }

  Future<DocumentoEmitido> obter(int id) async {
    final response = await _apiClient.dio.get<Map<String, dynamic>>(
      '/DocumentosEmitido/$id',
    );
    return DocumentoEmitido.fromJson(response.data ?? {});
  }

  Future<void> atualizar(int id, Map<String, dynamic> payload) async {
    await _apiClient.dio.put(
      '/DocumentosEmitido/atualizar/$id',
      data: payload,
    );
  }

  Future<List<RelationOption>> templates() async {
    final response = await _apiClient.dio.get<List<dynamic>>(
      '/TemplatesDocumento',
    );
    return _options(response.data ?? []);
  }

  Future<List<RelationOption>> pessoas() async {
    final response =
        await _apiClient.dio.get<List<dynamic>>('/Pessoa/selecionar');
    return _options(response.data ?? []);
  }

  Future<List<RelationOption>> comunidades() async {
    final response = await _apiClient.dio.get<List<dynamic>>(
      '/Comunidade/selecionar',
    );
    return _options(response.data ?? []);
  }

  Future<List<RelationOption>> estruturas() async {
    final response = await _apiClient.dio.get<List<dynamic>>(
      '/EstruturasIgreja/selecionar',
    );
    return _options(response.data ?? []);
  }

  Future<List<RelationOption>> assinantes() async {
    final response = await _apiClient.dio.get<List<dynamic>>(
      '/AssinantesDocumento',
    );
    return _options(response.data ?? []);
  }

  Uri pdfPublicoUrl(DocumentoEmitido documento) {
    final base = AppConfig.apiBaseUrl.replaceFirst(RegExp(r'/api/?$'), '');
    return Uri.parse(
      '$base/api/DocumentosEmitido/validar-documento/${documento.codigoValidacao}/pdf',
    );
  }

  List<RelationOption> _options(List<dynamic> data) {
    return data
        .whereType<Map<String, dynamic>>()
        .map(RelationOption.fromJson)
        .where((option) => option.id > 0)
        .toList()
      ..sort((a, b) => a.label.compareTo(b.label));
  }
}
