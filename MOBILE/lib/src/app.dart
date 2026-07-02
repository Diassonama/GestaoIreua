import 'package:flutter/material.dart';

import 'core/api_client.dart';
import 'core/app_config.dart';
import 'core/session_controller.dart';
import 'core/token_storage.dart';
import 'features/auth/data/auth_repository.dart';
import 'features/auth/presentation/login_page.dart';
import 'features/comunidades/data/comunidade_repository.dart';
import 'features/comunidades/presentation/comunidade_form_page.dart';
import 'features/comunidades/presentation/comunidades_page.dart';
import 'features/documentos/data/documento_repository.dart';
import 'features/documentos/presentation/documento_form_page.dart';
import 'features/documentos/presentation/documentos_page.dart';
import 'features/estruturas/data/estrutura_repository.dart';
import 'features/estruturas/presentation/estrutura_form_page.dart';
import 'features/estruturas/presentation/estruturas_page.dart';
import 'features/financeiro/data/financeiro_repository.dart';
import 'features/financeiro/presentation/pagar_documentos_page.dart';
import 'features/home/home_page.dart';
import 'features/pessoas/data/pessoa_repository.dart';
import 'features/pessoas/presentation/pessoa_form_page.dart';
import 'features/pessoas/presentation/pessoas_page.dart';
import 'features/splash/splash_page.dart';
import 'features/visitantes/data/visitante_repository.dart';
import 'features/visitantes/presentation/visitante_form_page.dart';
import 'features/visitantes/presentation/visitantes_page.dart';

class IreuaApp extends StatefulWidget {
  const IreuaApp({super.key});

  @override
  State<IreuaApp> createState() => _IreuaAppState();
}

class _IreuaAppState extends State<IreuaApp> {
  late final TokenStorage _tokenStorage;
  late final ApiClient _apiClient;
  late final AuthRepository _authRepository;
  late final VisitanteRepository _visitanteRepository;
  late final ComunidadeRepository _comunidadeRepository;
  late final EstruturaRepository _estruturaRepository;
  late final DocumentoRepository _documentoRepository;
  late final PessoaRepository _pessoaRepository;
  late final FinanceiroRepository _financeiroRepository;
  late final SessionController _session;

  @override
  void initState() {
    super.initState();
    _tokenStorage = const TokenStorage();
    _apiClient = ApiClient(AppConfig.apiBaseUrl, _tokenStorage);
    _authRepository = AuthRepository(_apiClient, _tokenStorage);
    _visitanteRepository = VisitanteRepository(_apiClient);
    _comunidadeRepository = ComunidadeRepository(_apiClient);
    _estruturaRepository = EstruturaRepository(_apiClient);
    _documentoRepository = DocumentoRepository(_apiClient);
    _pessoaRepository = PessoaRepository(_apiClient);
    _financeiroRepository = FinanceiroRepository(_apiClient);
    _session = SessionController(_authRepository)..restore();
  }

  @override
  Widget build(BuildContext context) {
    return AnimatedBuilder(
      animation: _session,
      builder: (context, _) {
        return MaterialApp(
          title: 'IREUA Mobile',
          debugShowCheckedModeBanner: false,
          theme: ThemeData(
            useMaterial3: true,
            colorScheme: ColorScheme.fromSeed(
              seedColor: const Color(0xFF176B5B),
              brightness: Brightness.light,
            ),
            scaffoldBackgroundColor: const Color(0xFFF6F8F7),
            inputDecorationTheme: const InputDecorationTheme(
              border: OutlineInputBorder(),
            ),
            cardTheme: const CardThemeData(
              elevation: 0,
              shape: RoundedRectangleBorder(
                borderRadius: BorderRadius.all(Radius.circular(8)),
              ),
            ),
          ),
          home: _session.loading
              ? const SplashPage()
              : _session.isAuthenticated
                  ? HomePage(session: _session)
                  : LoginPage(session: _session),
          routes: {
            ComunidadesPage.routeName: (_) => ComunidadesPage(
                  repository: _comunidadeRepository,
                ),
            ComunidadeFormPage.routeName: (context) {
              final args = ModalRoute.of(context)?.settings.arguments;
              return ComunidadeFormPage(
                repository: _comunidadeRepository,
                comunidade: args is ComunidadeFormArgs ? args.comunidade : null,
              );
            },
            EstruturasPage.routeName: (_) => EstruturasPage(
                  repository: _estruturaRepository,
                ),
            EstruturaFormPage.routeName: (context) {
              final args = ModalRoute.of(context)?.settings.arguments;
              return EstruturaFormPage(
                repository: _estruturaRepository,
                estrutura: args is EstruturaFormArgs ? args.estrutura : null,
              );
            },
            DocumentosPage.routeName: (_) => DocumentosPage(
                  repository: _documentoRepository,
                ),
            DocumentoFormPage.routeName: (context) {
              final args = ModalRoute.of(context)?.settings.arguments;
              return DocumentoFormPage(
                repository: _documentoRepository,
                documento: args is DocumentoFormArgs ? args.documento : null,
              );
            },
            PessoasPage.routeName: (_) => PessoasPage(
                  repository: _pessoaRepository,
                ),
            PessoaFormPage.routeName: (context) {
              final args = ModalRoute.of(context)?.settings.arguments;
              return PessoaFormPage(
                repository: _pessoaRepository,
                pessoa: args is PessoaFormArgs ? args.pessoa : null,
              );
            },
            PagarDocumentosPage.routeName: (_) => PagarDocumentosPage(
                  repository: _financeiroRepository,
                ),
            VisitantesPage.routeName: (_) => VisitantesPage(
                  repository: _visitanteRepository,
                ),
            VisitanteFormPage.routeName: (context) {
              final visitante = ModalRoute.of(context)?.settings.arguments;
              return VisitanteFormPage(
                repository: _visitanteRepository,
                visitante:
                    visitante is VisitanteFormArgs ? visitante.visitante : null,
              );
            },
          },
        );
      },
    );
  }
}
