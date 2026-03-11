class StoryModel {

    constructor(title, previewImageUrl, scoreType, requiredScore, duration = null) {
        this.title = title;
        this.previewImageUrl = previewImageUrl;

        this.duration = duration;
        this.nodes = new Map();
        this.startNode = null;
        this.scoreType = scoreType;
        this.requiredScore = requiredScore;
    }

    addNode(node) {
        this.nodes.set(node.id, node);
    }

    getNode(nodeId) {
        return this.nodes.get(nodeId);
    }
}

export {
    StoryModel
}