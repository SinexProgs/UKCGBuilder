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
			MyGameInstance.SetFullscreen(1);
		else
			MyGameInstance.SetFullscreen(0);
	},
	
	DebugLog: function (messagePtr) {
		message = UTF8ToString(messagePtr);
		console.log(message);
	}
};

mergeInto(LibraryManager.library, UKCGWebGLPlugin);