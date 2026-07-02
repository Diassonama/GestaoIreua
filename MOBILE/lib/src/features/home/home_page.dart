import 'package:flutter/material.dart';

import '../../core/session_controller.dart';
import '../comunidades/presentation/comunidades_page.dart';
import '../documentos/presentation/documentos_page.dart';
import '../estruturas/presentation/estruturas_page.dart';
import '../financeiro/presentation/pagar_documentos_page.dart';
import '../pessoas/presentation/pessoas_page.dart';
import '../visitantes/presentation/visitantes_page.dart';

class HomePage extends StatelessWidget {
  const HomePage({required this.session, super.key});

  final SessionController session;

  @override
  Widget build(BuildContext context) {
    final user = session.session;

    return Scaffold(
      appBar: AppBar(
        title: const Text('IREUA Mobile'),
        actions: [
          IconButton(
            tooltip: 'Sair',
            onPressed: session.logout,
            icon: const Icon(Icons.logout),
          ),
        ],
      ),
      body: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          Card(
            child: Padding(
              padding: const EdgeInsets.all(16),
              child: Row(
                children: [
                  const CircleAvatar(
                    radius: 28,
                    child: Icon(Icons.person_outline),
                  ),
                  const SizedBox(width: 14),
                  Expanded(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text(
                          user?.nomeCompleto ?? 'Utilizador IREUA',
                          style: Theme.of(context).textTheme.titleMedium,
                        ),
                        const SizedBox(height: 2),
                        Text(user?.role ?? 'Sessao ativa'),
                      ],
                    ),
                  ),
                ],
              ),
            ),
          ),
          const SizedBox(height: 16),
          _HomeTile(
            icon: Icons.church_outlined,
            title: 'Comunidades',
            subtitle: 'Consultar, cadastrar e atualizar comunidades',
            onTap: () =>
                Navigator.of(context).pushNamed(ComunidadesPage.routeName),
          ),
          const SizedBox(height: 8),
          _HomeTile(
            icon: Icons.account_tree_outlined,
            title: 'Estruturas',
            subtitle: 'Consultar, cadastrar e atualizar estruturas',
            onTap: () =>
                Navigator.of(context).pushNamed(EstruturasPage.routeName),
          ),
          const SizedBox(height: 8),
          _HomeTile(
            icon: Icons.description_outlined,
            title: 'Documentos',
            subtitle: 'Consultar documentos emitidos e abrir PDF',
            onTap: () =>
                Navigator.of(context).pushNamed(DocumentosPage.routeName),
          ),
          const SizedBox(height: 8),
          _HomeTile(
            icon: Icons.people_outline,
            title: 'Pessoas',
            subtitle: 'Consultar, cadastrar e atualizar ministros',
            onTap: () => Navigator.of(context).pushNamed(PessoasPage.routeName),
          ),
          const SizedBox(height: 8),
          _HomeTile(
            icon: Icons.payments_outlined,
            title: 'Pagar documentos',
            subtitle: 'Registar pagamentos de documentos pendentes',
            onTap: () =>
                Navigator.of(context).pushNamed(PagarDocumentosPage.routeName),
          ),
          const SizedBox(height: 8),
          _HomeTile(
            icon: Icons.recent_actors_outlined,
            title: 'Visitantes',
            subtitle: 'Consultar, cadastrar e atualizar visitantes',
            onTap: () =>
                Navigator.of(context).pushNamed(VisitantesPage.routeName),
          ),
        ],
      ),
    );
  }
}

class _HomeTile extends StatelessWidget {
  const _HomeTile({
    required this.icon,
    required this.title,
    required this.subtitle,
    required this.onTap,
  });

  final IconData icon;
  final String title;
  final String subtitle;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    return Card(
      child: ListTile(
        leading: Icon(icon),
        title: Text(title),
        subtitle: Text(subtitle),
        trailing: const Icon(Icons.chevron_right),
        onTap: onTap,
      ),
    );
  }
}
