ALTER TABLE CheckList
	 Add HideMachineServiceCheckpointIfNoLabelSet bit;
GO

Update CheckList Set CheckPointLabels = '{"label0": "0","label1": "1","label2": "2","label3": "3","explaination":"NA: Ikke relevant, 0: OK, 1: Feil rettes, ingen etterkontroll, 2: Feil rettes, krever etterkontroll,3: Anbefalt bruksforbud, krever etterkontroll, -: Ikke aktuell"}';