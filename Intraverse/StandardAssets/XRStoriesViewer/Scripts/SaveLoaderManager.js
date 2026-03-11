import * as StoryNodeModels from './Model/NodeModel.js';
import * as Model from './Model/StoryModel.js';

class SaveLoaderManager {
    constructor() {
        this.stories = [];
        this.words = [];
    }

	loadSave(save) {
		save["PROCESS_EDITOR"]["goals"].forEach(story => {

			let storyModel = new Model.StoryModel(story.graphName, story.thumbnailId, story.scoreType, story.requiredScore, story.duration);

			story.nodes.forEach(node => {
				var type = node.nodeType.split(".");
				var shortType = type[type.length - 1];

				let nodeModel = null;
				switch (shortType) {
					case "GoalSuccessNode":
						nodeModel = new StoryNodeModels.EndNodeModel(node);
						break;
					case "GoalStartNode":
						nodeModel = new StoryNodeModels.StartNodeModel(node);
						if (storyModel.startNode == null) {
							storyModel.startNode = nodeModel;
						} else {
							console.log("Error : only one start node per story !");
                        }
						break;
					case "VideoNode":
						nodeModel = new StoryNodeModels.VideoNodeModel(node, this.words.get(node.titleId.toString()).get('EN'));
						break;
					case "MenuNode":
						nodeModel = new StoryNodeModels.MenuNodeModel(node);
						break;
					case "QuizzNode":
						nodeModel = new StoryNodeModels.QuizzNodeModel(node);
						break;
				}

				if (nodeModel != null)
					storyModel.addNode(nodeModel);
			});

			story.connections.forEach(co => {
				let startNode = storyModel.getNode(co.startNodeId);
				let endNode = storyModel.getNode(co.endNodeId);
					
				startNode.setNextNode(co.startPortId, endNode);
			});

			this.stories.push(storyModel);
		});
	}

	loadTranslations(save) {

		let words = new Map();

		var allTextLines = save.split(/\r?\n/);

		var headers = allTextLines[0].split(',');
		var lines = [];

		for (var i = 1; i < allTextLines.length; i++) {

			var data = this.getColumnsFromLine(allTextLines[i]);

			if (data.length == headers.length) {
				var tmp = new Map();

				for (var j = 2; j < headers.length; j++) {
					tmp.set(headers[j].substring(1, headers[j].length - 1), data[j].substring(1, data[j].length - 1));
				}
				
				words.set(data[0].substring(1, data[0].length - 1), tmp);
			}
		}

		this.words = words;

		return words;
	}

	getColumnsFromLine(line){

		let res = [];

 		let countQuote = 0;
        let str = "";
        for (let i = 0; i < line.length; i++)
        {
            if (line[i] == "," && countQuote % 2 == 0)
            {
                res.push(str);
                str = "";
                continue;
	        }

            if (line[i] == "\"")
                countQuote++;

            str += line[i];
        }

        res.push(str);

        return res;
	}
}

export {
	SaveLoaderManager
}