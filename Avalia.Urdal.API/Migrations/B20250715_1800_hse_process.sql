ALTER TABLE HSEProcessDiagram
    ADD
        UseMermaidDiagram bit DEFAULT 0,
		    MermaidDiagram VARCHAR(MAX) NULL