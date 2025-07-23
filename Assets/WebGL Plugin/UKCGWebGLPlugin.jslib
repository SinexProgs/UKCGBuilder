var UKCGWebGLPlugin = {
	hasUnsavedChanges: false,

	SetUnsavedChangesState: function (state) {
		this.hasUnsavedChanges = state;
	},

	InitializeEditor: function (gameObjectNamePtr, methodNamePtr) {
		gameObjectName = UTF8ToString(gameObjectNamePtr);
		methodName = UTF8ToString(methodNamePtr);

		window.onbeforeunload = function () {
			SendMessage(gameObjectName, methodName);
			if (this.hasUnsavedChanges)
				return 'You have made unsaved changes. Are you sure you want to leave?';
		};
	},

	SetFullscreenWebGL: function (fullscreen) {
		if (fullscreen)
			SetFullscreen(1);
		else
			SetFullscreen(0);
	}
};

mergeInto(LibraryManager.library, UKCGWebGLPlugin);