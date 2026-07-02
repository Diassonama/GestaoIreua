import '../../../core/api_client.dart';
import '../../visitantes/data/relation_option.dart';
import 'estrutura.dart';

class EstruturaRepository {
  EstruturaRepository(this._apiClient);

  final ApiClient _apiClient;

  Future<List<Estrutura>> listar() async {
    final response =
        await _apiClient.dio.get<List<dynamic>>('/EstruturasIgreja');
    return (response.data ?? [])
        .whereType<Map<String, dynamic>>()
        .map(Estrutura.fromJson)
        .toList();
  }

  Future<void> cadastrar(Estrutura estrutura) async {
    await _apiClient.dio
        .post('/EstruturasIgreja/cadastrar', data: estrutura.toPayload());
  }

  Future<void> atualizar(Estrutura estrutura) async {
    await _apiClient.dio.put(
      '/EstruturasIgreja/atualizar/${estrutura.id}',
      data: estrutura.toPayload(),
    );
  }

  Future<List<RelationOption>> comunidades() async {
    final response =
        await _apiClient.dio.get<List<dynamic>>('/Comunidade/selecionar');
    return _options(response.data ?? []);
  }

  Future<List<RelationOption>> municipios() async {
    final response =
        await _apiClient.dio.get<List<dynamic>>('/Municipio/selecionar');
    return (response.data ?? [])
        .whereType<Map<String, dynamic>>()
        .map((json) => RelationOption.fromJson(json, useMunicipioName: true))
        .where((option) => option.id > 0)
        .toList()
      ..sort((a, b) => a.label.compareTo(b.label));
  }

  Future<List<RelationOption>> tiposEstrutura() async {
    final response = await _apiClient.dio.get<List<dynamic>>('/TiposEstrutura');
    return _options(response.data ?? []);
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
