/*
 * Base class for all story nodes.
 */
class NodeModel {

	constructor(nodeData) {
		this.id = nodeData.id;
		this.titleId = nodeData.titleId?.toString() ?? "";
		this.nextNode = null;
	}

	setNextNode(outputPortId, nextNode) {
		this.nextNode = nextNode;
	}

	getNextNode() {
		return this.nextNode;
	}

	clear() {}
}

/*
 * Represents the start of a story. 
 */
class StartNodeModel extends NodeModel {
	constructor(nodeData) {
		super(nodeData);
	}
}

/*
 * Represents the end of a story.
 */
class EndNodeModel extends NodeModel {
	constructor(nodeData) {
		super(nodeData);
	}
}

/*
 * Represents a 360 video in the sorty.
 */
class VideoNodeModel extends NodeModel {
	constructor(nodeData, title) {
		super(nodeData);

		this.title = title;
		this.videoUrl = nodeData.videoResourceId;
		this.layoutType = nodeData.videoLayout;
		this.videoOffset = nodeData.videoOffset;
		this.waitForVideoEnding = nodeData.waitForVideoEnding;
	}
}

/*
 * Represents a menu in a story.
 */
class MenuNodeModel extends NodeModel {
	constructor(nodeData) {
		super(nodeData);

		this.number = nodeData.number;
		this.headerSentenceId = nodeData.headerSentenceId.toString();
		this.showPreviousAnswers = nodeData.showPreviousAnswers;
		this.options = [];
		this.optionsRemoved = [];

		nodeData.options.forEach(op => {
			this.options.push(new MenuOption(op));
		});

		this.selectedOption = null;
	}

	clear() {
		super.clear();

		this.optionsRemoved.forEach(op => this.options.push(op));
		this.optionsRemoved = [];
    }


	setNextNode(outputPortId, nextNode) {
		var option = this.options.find(op => op.associatedPortId == outputPortId);
		if (option != null) {
			option.nextNode = nextNode;
		} else {
			console.log("Impossible to find an menu option associated to this port : " + outputPortId);
		}
	}

	getNextNode() {
		return selectedOption?.nextNode;
	}

	hideOption(option) {
		let index = this.options.indexOf(option);

		if (index > -1) {
			this.options.splice(index, 1); // 2nd parameter means remove one item only
		} else {
			console.log("INTERNAL ERROR");
        }

		this.optionsRemoved.push(option);
    }
}

/*
 * Represents a quizz in a story.
 */
class QuizzNodeModel extends MenuNodeModel {
	constructor(nodeData) {
		super(nodeData);

		this.randomAnswer = nodeData.randomAnswer;
		this.doNotRepeatWrongAnswers = nodeData.doNotRepeatWrongAnswers;
		this.showCorrection = nodeData.showCorrection;
		this.validationLabelId = nodeData.validationLabelId.toString();

		this.options = [];

		nodeData.options.forEach(op => {
			this.options.push(new QuizzOption(op));
		});
	}

	suffleAnswsers() {
		for (let i = this.options.length - 1; i > 0; i--) {
			const j = Math.floor(Math.random() * (i + 1));
			[this.options[i], this.options[j]] = [this.options[j], this.options[i]];
		}
    }
}

/*
 * Represents an option for MenuNodeModel.
 */
class MenuOption {
	constructor(optionData) {
		this.textId = optionData.textId.toString();
		this.associatedPortId = optionData.associatedPortId;
		this.nextNode = null;
	}
}

/*
 * Represents an option for QuizzNodeModel.
 */
class QuizzOption extends MenuOption {
	constructor(optionData) {
		super(optionData);

		this.thumbnailId = optionData.thumbnailId;
		this.score = optionData.score;
		this.isCorrect = optionData.isCorrect;
	}
}

export {
	StartNodeModel, EndNodeModel, VideoNodeModel, MenuNodeModel, QuizzNodeModel
}