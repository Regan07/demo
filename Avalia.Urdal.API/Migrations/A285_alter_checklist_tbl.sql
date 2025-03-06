ALTER TABLE CheckList
	 Add HideMachineServiceCheckpointIfNoLabelSet bit;
GO


Update CheckList Set CheckPointLabels = '{"explaination":"NA: Ikke relevant, 0: OK, 1: Feil rettes, ingen etterkontroll, 2: Feil rettes, krever etterkontroll,3: Anbefalt bruksforbud, krever etterkontroll, -: Ikke aktuell"}' WHERE CheckPointLabels IS NULL;