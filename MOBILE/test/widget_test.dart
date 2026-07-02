import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';

import 'package:ireua_mobile/src/app.dart';

void main() {
  testWidgets('IREUA app starts', (WidgetTester tester) async {
    await tester.pumpWidget(const IreuaApp());
    await tester.pump();

    expect(find.byType(CircularProgressIndicator), findsOneWidget);
  });
}
