import ArrayUtils from './ArrayUtils.js'
import * as THREE from '../three/three.module.js';
import { GLTFLoader } from '../three/jsm/loaders/GLTFLoader.js';
import ThreeMeshUI from '../three-mesh-ui/three-mesh-ui.js';
import * as NodeModels from './Model/NodeModel.js';
import { lang } from './lang.js';

/////////////
//  Resources
/////////////

const currentLang = 'fr';
//Font

/*const titleFont = '/fonts/Decker-msdf/Decker-msdf.json';
const titleFontTexture = '/fonts/Decker-msdf/Decker.png';*/

/*const textFont = '/fonts/calibri-msdf/calibri-msdf.json';
const textFontTexture = '/fonts/calibri-msdf/calibri.png';*/

const textBoldFont = '../fonts/calibrib-msdf/calibrib-msdf.json';
const textBoldFontTexture = '../fonts/calibrib-msdf/calibrib.png';

const textFont = textBoldFont;
const textFontTexture = textBoldFontTexture;

const titleFont = textBoldFont;
const titleFontTexture = textBoldFontTexture;

//load a dictionary of urls in an empty dictionary of textures.
function loadTextures(urlMap, textureMap, onFinish, onProgress) {
    let n = Object.keys(urlMap).length;
    let i = 0;
    if (onProgress)
        onProgress(i / n);
    for (let k in urlMap) {
        // instantiate a loader
        let loader = new THREE.TextureLoader();
        // load a resource
        loader.load(
            // resource URL
            urlMap[k],
            // onLoad callback
            function (texture) {
                textureMap[k] = texture;
                i++
                if (onProgress)
                    onProgress(i / n);
                if (i >= n && onFinish)
                    onFinish();
            },
            // onProgress callback currently not supported
            undefined,
            // onError callback
            function (err) {
                console.error('Texture failed to be loaded: ' + urlMap[k]);
                textureMap[k] = null;
                i++
                if (onProgress)
                    onProgress(i / n);
                if (i >= n && onFinish)
                    onFinish();
            }
        );
    }
}

//
// Home

let homeScene = null;
let _homeScene = "../Scene/scene_2.gltf";

function loadHomeScene(onFinish, onProgress) {
    const loader = new GLTFLoader();
    // Load a glTF resource
    loader.load(
        // resource URL
        _homeScene,
        // called when the resource is loaded
        function (gltf) {

            gltf.scene.traverse(function (node) {
                if (node.isMesh) {
                    node.castShadow = false;
                    node.receiveShadow = false;
                    node.transparent = false;
                }
            });
            gltf.scene.position.set(0, 0, 0);
            gltf.scene.rotation.set(0, -Math.PI / 3, 0);
            homeScene = gltf.scene;

            /*
            //  LIGHT
            //Create a PointLight and turn on shadows for the light
            const light = new THREE.PointLight(0xffffff, 0.7, 100);
            light.position.set(0, 3, 0);
            light.castShadow = true; // default false
            homeScene.add(light);
            //Set up shadow properties for the light
            light.shadow.mapSize.width = 512; // default
            light.shadow.mapSize.height = 512; // default
            light.shadow.camera.near = 0.5; // default
            light.shadow.camera.far = 500; // default
            */

            if (onFinish)
                onFinish();

        },
        // called while loading is progressing
        function (xhr) {
            if (onProgress)
                onProgress((xhr.loaded / xhr.total));

        },
        // called when loading has errors
        function (error) {
            console.error('GLTF scene failed to be loaded: ' + _homeScene);
            console.error(error);
            if (onFinish)
                onFinish();
        }
    );
}

let carouselTextures = {};
let _carouselTextures = {
    btn_next_disable: "../Textures/home/btn_next_DISABLE.png",
    btn_next_enable: "../Textures/home/btn_next_ENABLE_1.png",
    btn_next_hover: "../Textures/home/btn_next_HOVER_1.png",
    btn_next_press: "../Textures/home/btn_next_PRESS_1.png",
    btn_prev_disable: "../Textures/home/btn_previous_DISABLE.png",
    btn_prev_enable: "../Textures/home/btn_previous_ENABLE.png",
    btn_prev_hover: "../Textures/home/btn_previous_HOVER.png",
    btn_prev_press: "../Textures/home/btn_previous_PRESS.png",
    btn_card_enable: "../Textures/home/btn_video_ENABLE.png",
    btn_card_hover: "../Textures/home/btn_video_HOVER.png",
    btn_card_press: "../Textures/home/btn_video_PRESS.png",
    duration_white: "../Textures/home/time_frame_white.png",
    duration_black: "../Textures/home/time_frame_black.png"
};

function loadCarouselTextures(onFinish, onProgress) {
    loadTextures(_carouselTextures, carouselTextures, onFinish, onProgress);
}


//
// Video Player

let videoTextures = {};
let _videoTextures = {
    btn_home_enable: "../Textures/lecteur/home_ENABLE.png",
    btn_home_hover: "../Textures/lecteur/home_HOVER.png",
    btn_home_press: "../Textures/lecteur/home_PRESS.png",
    player_big_bg: "../Textures/lecteur/lecteur_big_bg.png",
    player_mini_bg: "../Textures/lecteur/lecteur_mini_bg.png",
    btn_pause_enable: "../Textures/lecteur/pause_ENABLE.png",
    btn_pause_hover: "../Textures/lecteur/pause_HOVER.png",
    btn_pause_press: "../Textures/lecteur/pause_PRESS.png",
    btn_play_enable: "../Textures/lecteur/play_ENABLE.png",
    btn_play_hover: "../Textures/lecteur/play_HOVER.png",
    btn_play_press: "../Textures/lecteur/play_PRESS.png",
    btn_sound_enable: "../Textures/lecteur/sound_ENABLE.png",
    btn_sound_hover: "../Textures/lecteur/sound_HOVER.png",
    btn_sound_press: "../Textures/lecteur/sound_PRESS.png"
};

function loadVideoTextures(onFinish, onProgress) {
    loadTextures(_videoTextures, videoTextures, onFinish, onProgress);
}


//
// Quizz

let quizzTextures = {};
let _quizzTextures = {
    btn_answer_disable: "../Textures/quizz/btn_answer_DISABLE.png",
    btn_answer_enable: "../Textures/quizz/btn_answer_ENABLE.png",
    btn_answer_false: "../Textures/quizz/btn_answer_FALSE.png",
    btn_answer_hover: "../Textures/quizz/btn_answer_HOVER.png",
    btn_answer_on: "../Textures/quizz/btn_answer_ON.png",
    btn_answer_true: "../Textures/quizz/btn_answer_TRUE.png",
    btn_enable: "../Textures/quizz/btn_ENABLE.png",
    btn_hover: "../Textures/quizz/btn_HOVER.png",
    btn_press: "../Textures/quizz/btn_PRESS.png",
    btn_home_enable: "../Textures/quizz/btn_home_ENABLE.png",
    btn_home_hover: "../Textures/quizz/btn_home_HOVER.png",
    btn_home_press: "../Textures/quizz/btn_home_PRESS.png",
    btn_img_answer_disable: "../Textures/quizz/btn_img_answer_DISABLE.png",
    btn_img_answer_enable: "../Textures/quizz/btn_img_answer_ENABLE.png",
    btn_img_answer_false: "../Textures/quizz/btn_img_answer_FALSE.png",
    btn_img_answer_hover: "../Textures/quizz/btn_img_answer_HOVER.png",
    btn_img_answer_on: "../Textures/quizz/btn_img_answer_ON.png",
    btn_img_answer_true: "../Textures/quizz/btn_img_answer_TRUE.png",
    btn_next_enable: "../Textures/quizz/btn_next_ENABLE.png",
    btn_next_hover: "../Textures/quizz/btn_next_HOVER.png",
    btn_next_press: "../Textures/quizz/btn_next_PRESS.png",
    btn_retry_enable: "../Textures/quizz/btn_retry_ENABLE.png",
    btn_retry_hover: "../Textures/quizz/btn_retry_HOVER.png",
    btn_retry_press: "../Textures/quizz/btn_retry_PRESS.png",
    question_bar_bg: "../Textures/quizz/question_bar_bg.png",
    question_number: "../Textures/quizz/question_number.png",
    quizz_bg: "../Textures/quizz/quizz_bg.png",
    quizz_bg_header: "../Textures/quizz/header.png",
    quizz_bg_header_top: "../Textures/quizz/header_top.png",
    quizz_bg_footer: "../Textures/quizz/footer.png",
    quizz_bg_body: "../Textures/quizz/body.png",
    quizz_false: "../Textures/quizz/quizz_false.png",
    quizz_true: "../Textures/quizz/quizz_true.png",
    score_bg: "../Textures/quizz/score_bg.png",
    score_display: "../Textures/quizz/score_display.png",
    time_bar: "../Textures/quizz/time_bar.png",
    time_bar_DISABLE: "../Textures/quizz/time_bar_DISABLE.png",
    time_progressive_bar: "../Textures/quizz/time_progressive_bar.png"
};

function loadQuizzTextures(onFinish, onProgress) {
    loadTextures(_quizzTextures, quizzTextures, onFinish, onProgress);
}

//
// ALL

function loadAssets(onFinish, onProgress) {
    let progress1 = 0,progress2 = 0, progress3 = 0,progress4 = 0;
    let n1 = Object.keys(_carouselTextures).length;
    let n2 = Object.keys(_videoTextures).length;
    let n3 = Object.keys(_quizzTextures).length;
    let n = 1 + n1 + n2 + n3;

    let computeProgress = function () {
        let progress = (progress1 * n1 + progress2 * n2 + progress3 * n3 + progress4) / n;
        if (onProgress)
            onProgress(progress);
        if (progress >= 1 && onFinish)
            onFinish();
    };

    loadCarouselTextures(function () { console.log("carousel's textures loaded"); }, function (p1) { progress1 = p1; computeProgress(); });
    loadVideoTextures(function () { console.log("video player's textures loaded"); }, function (p2) { progress2 = p2; computeProgress(); });
    loadQuizzTextures(function () { console.log("quizz's textures loaded"); }, function (p3) { progress3 = p3; computeProgress(); });
    loadHomeScene(function () { console.log("Home scene loaded"); progress4 = 1; computeProgress(); }, null);
}

/////////////
//  CONTENT
/////////////

class Story {

    constructor(model, previewImageUrl, duration = null) {
        this.model = model;

        this.title = model.title;

        this.previewImageUrl = previewImageUrl;

        this.duration = duration;
    }

    onSelected() {}
}

class TextBubble {
    constructor(text, options) {
        this.text = text;
        this.title = options && options.title ? options.title : null;
        this.number = options && options.number ? options.number : null;
        this.progress = options && options.progress ? Math.min(Math.max(options.progress, 0.0), 1.0) : 0;
        this.displayProgress = options && 'progress' in options ? true : false;
    }
}

class QuizzBubble extends TextBubble{

    constructor(model, isSimpleMenu, question, answers, options = {}) {
        
        super(question, options);

        this.model = model;

        this._answer = null;
        this.answers = answers;
        this.displayAsPictures = options && options.displayAsPictures ? options.displayAsPictures : false;
        this.displayCorrection = options && options.displayCorrection ? options.displayCorrection : false;
        this.isConclusion = options && options.isConclusion ? options.isConclusion : false;

        this.validationLabel = options && options.validationLabel ? options.validationLabel : "";

        this.isSimpleMenu = isSimpleMenu;
    }

    get answer() {
        return this._answer;
    }

    set answer(value) {
        if (this._answer !== value) {
            this._answer = value;
            this.answerChanged(value);
        }
    }

    answerChanged(answer) { }
}

class QuizzOption {
    constructor( quizzOptionModel, text, options, isDirectLink = false) {

        this.quizzOptionModel = quizzOptionModel;

        this.text = text;
        this.valid = options && options.valid ? options.valid : false;
        this.picture = options && options.picture ? options.picture : null;
        this.link = options && options.link ? options.link : null;

        this._selected = false;
        this.isDirectLink = isDirectLink;
    }

    get selected() {
        return this._selected;
    }

    set selected(value) {
        if (this._selected !== value) {
            this._selected = value;
            this.valueChanged(value);
        }
    }

    valueChanged(value) { }
}


/////////////
//  Menus
/////////////

class VRMenu extends THREE.Object3D {

    constructor(container) {
        super();
        this.interactiveObjects = [];
        this.interactiveObjects = [];
        this.contents = [];
        this.container = container;
    }

    //Events

    onInteractiveContentCreated(content) { }

    onInteractiveContentRemoved(content) { }

    //Mechanisms to be extended

    clear() {
        for (let i = 0; i < this.interactiveObjects.length; i++) {
            this.onInteractiveContentRemoved(this.interactiveObjects[i]);
        }
        this.interactiveObjects = [];

        if (this.container) {
            for (let i = 0; i < this.contents.length; i++) {
                this.container.remove(this.contents[i]);
            }
        }
        this.contents = [];
    }

}

/////////////
//  Carousel
/////////////

class StoriesCarousel extends VRMenu {

    constructor(maxDisplayedCards = 3) {

        super( new ThreeMeshUI.Block({
            fontSize: 0.15,
            justifyContent: 'center',
            alignContent: 'center',
            padding: 0.01,
            borderRadius: 0,
            backgroundOpacity: 0,
            contentDirection: 'row',
            fontFamily: textFont,
            fontTexture: textFontTexture,
        }));

        this.maxDisplayedCards = maxDisplayedCards;
        this.stories = [];
        this.offset = 0;
        this.add(this.container);

        this.nextBtn = new ThreeMeshUI.Block({
            width: 0.512,
            height: 0.768,
            borderRadius: 0,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            offset: 0.01
        });
        this.add(this.nextBtn);
        this.nextBtn.position.set(2, 0, 0.2);
        this.nextBtn.rotation.set(0, -Math.PI / 6, 0);

        // Options for component.setupState().
        // It must contain a 'state' parameter, which you will refer to with component.setState( 'name-of-the-state' ).
        const nextHoveredStateAttributes = {
            state: "hovered",
            attributes: {
                backgroundTexture: carouselTextures.btn_next_hover,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                offset: 0.1
            }
        };

        const nextIdleStateAttributes = {
            state: "idle",
            attributes: {
                offset: 0.01,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                backgroundTexture: carouselTextures.btn_next_enable
            }
        };

        const nextDisaStateAttributes = {
            state: "disable",
            attributes: {
                offset: 0.01,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                backgroundTexture: carouselTextures.btn_next_disable
            }
        };

        const nextSelectedAttributes = {
            backgroundTexture: carouselTextures.btn_next_disable,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            offset: 0.1
        };

        // Create states for the button.
        // In the loop, we will call component.setState( 'state-name' ) when mouse hover or click
        this.nextBtn.setupState({
            state: "selected",
            attributes: nextSelectedAttributes,
            onSet: () => {
                this.next();
            }
        });
        this.nextBtn.setupState(nextHoveredStateAttributes);
        this.nextBtn.setupState(nextIdleStateAttributes);
        this.nextBtn.setupState(nextDisaStateAttributes);

        this.prevBtn = new ThreeMeshUI.Block({
            width: 0.512,
            height: 0.768,
            borderRadius: 0,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            offset: 0.01
        });
        this.add(this.prevBtn);
        this.prevBtn.position.set(-2, 0, 0.2);
        this.prevBtn.rotation.set(0, Math.PI / 6, 0);

        // Options for component.setupState().
        // It must contain a 'state' parameter, which you will refer to with component.setState( 'name-of-the-state' ).
        const prevHoveredStateAttributes = {
            state: "hovered",
            attributes: {
                backgroundTexture: carouselTextures.btn_prev_hover,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                offset: 0.1
            }
        };

        const prevDisaStateAttributes = {
            state: "disable",
            attributes: {
                offset: 0.01,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                backgroundTexture: carouselTextures.btn_prev_disable
            }
        };

        const prevIdleStateAttributes = {
            state: "idle",
            attributes: {
                offset: 0.01,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                backgroundTexture: carouselTextures.btn_prev_enable
            }
        };

        const prevSelectedAttributes = {
            backgroundTexture: carouselTextures.btn_prev_disable,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            offset: 0.1
        };

        // Create states for the button.
        // In the loop, we will call component.setState( 'state-name' ) when mouse hover or click
        this.prevBtn.setupState({
            state: "selected",
            attributes: prevSelectedAttributes,
            onSet: () => {
                this.prev();
            }
        });
        this.prevBtn.setupState(prevHoveredStateAttributes);
        this.prevBtn.setupState(prevIdleStateAttributes);
        this.prevBtn.setupState(prevDisaStateAttributes);


        /////
        this.update();

    }

    next() {
        this.offset ++;
        this.resetDisplay();
    }

    prev() {
        this.offset--;
        this.resetDisplay();
    }

    addStories(stories) {
        for (var i = 0; i < stories.length; i++)
            this.addStory(stories[i], false);
        this.update();
    }

    addStory(story, update = true) {
        this.stories.push(story);
        if (this.stories.length - this.offset <= this.maxDisplayedCards  ) {
            this.CreateStoryCard(story);
        }
    }

    CreateStoryCard(story) {

        //CARD

        let buttonOptions = {
            width: 1.024,
            height: 2.079,
            justifyContent: 'center',
            padding: 0,
            alignContent: 'center',
            margin: 0.04,
            borderRadius: 0,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            offset: 0.01,
            backgroundTexture: carouselTextures.btn_card_enable
        };

        // Options for component.setupState().
        // It must contain a 'state' parameter, which you will refer to with component.setState( 'name-of-the-state' ).
        const hoveredStateAttributes = {
            state: "hovered",
            attributes: {
                backgroundTexture: carouselTextures.btn_card_hover,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                offset: 0.1
            }
        };

        const idleStateAttributes = {
            state: "idle",
            attributes: {
                offset: 0.01,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                backgroundTexture: carouselTextures.btn_card_enable
            }
        };

        const selectedAttributes = {
            backgroundTexture: carouselTextures.btn_card_press,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            offset: 0.1
        };

        const card = new ThreeMeshUI.Block(buttonOptions);

        // Create states for the button.
        // In the loop, we will call component.setState( 'state-name' ) when mouse hover or click
        card.setupState({
            state: "selected",
            attributes: selectedAttributes,
            onSet: function (){ story.onSelected(); }
        });
        card.setupState(hoveredStateAttributes);
        card.setupState(idleStateAttributes);

        this.container.add(card);
        this.interactiveObjects.push(card);
        this.contents.push(card);
        this.onInteractiveContentCreated(card);

        // CAPTION
        const caption = new ThreeMeshUI.Block({
            height: 0.3,
            width: 0.92,
            alignContent: "center",
            justifyContent: "center",
            backgroundColor: new THREE.Color(0xff4444),
            backgroundOpacity: 0,
        });
        caption.add(
            new ThreeMeshUI.Text({ content: story.title })
        );
        card.add(caption);

        // PREVIEW
        let picture = new ThreeMeshUI.Block({
            height: 0.92,
            width: 0.92,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1
        });
        card.add(picture);
        
        let loader = new THREE.TextureLoader();
        loader.load(story.previewImageUrl, (texture) => {
            picture.set({
                backgroundTexture: texture
            });
        });

        // TIME
        let time = new ThreeMeshUI.Block({
            height: 0.18,
            width: 0.3497,
            margin: 0.064,
            fontSize: 0.13,
            alignContent: "center",
            justifyContent: "center",
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            backgroundTexture: carouselTextures.duration_white,
            padding : .01,
        });
        time.add(
            new ThreeMeshUI.Text({ content: story.duration ? story.duration : '10:29' })
        );
        card.add(time);
    }

    update() {

        this.onInteractiveContentRemoved(this.nextBtn);
        ArrayUtils.remove(this.interactiveObjects, this.nextBtn);
        if (this.stories.length - this.offset <= this.maxDisplayedCards) {
            this.nextBtn.setState('disable');
        } else {
            this.interactiveObjects.push(this.nextBtn);
            this.onInteractiveContentCreated(this.nextBtn);
            this.nextBtn.setState('idle');
        }

        this.onInteractiveContentRemoved(this.prevBtn);
        ArrayUtils.remove(this.interactiveObjects, this.prevBtn);
        if (this.offset <= 0) {
            this.prevBtn.setState('disable');
        } else {
            this.interactiveObjects.push(this.prevBtn);
            this.onInteractiveContentCreated(this.prevBtn);
            this.prevBtn.setState('idle');
        }

        this.container.update(true, true, true);
    }

    clear() {
        this.stories = [];
        this.offset = 0;
        this.resetDisplay();
    }

    resetDisplay() {
        super.clear(); // call parent stop
        //Do some additonnal stuff
        ArrayUtils.remove(this.interactiveObjects, this.nextBtn);
        ArrayUtils.remove(this.interactiveObjects, this.prevBtn);
        for (var i = this.offset; i < this.offset + 3 && i < this.stories.length; i++) {
            this.CreateStoryCard(this.stories[i]);
        }
        this.update();
    }

}

/////////////
//  Story player
/////////////

class VR360Player extends THREE.Object3D {

    constructor() {

        super();

        //// GEOMETRIES
        //

        // mono
        this.monoGeometry = new THREE.SphereGeometry(500, 60, 40);
        // invert the geometry on the x-axis so that all of the faces point inward
        this.monoGeometry.scale(- 1, 1, 1);

        // left
        this.stereoGeometryL = new THREE.SphereGeometry(500, 60, 40);
        // invert the geometry on the x-axis so that all of the faces point inward
        this.stereoGeometryL.scale(- 1, 1, 1);
        //Udptade uvs to display the texture's left part
        const uvs1 = this.stereoGeometryL.attributes.uv.array;
        for (let i = 0; i < uvs1.length; i += 2) {
            uvs1[i] *= 0.5;
        }

        //right
        this.stereoGeometryR = new THREE.SphereGeometry(500, 60, 40);
        this.stereoGeometryR.scale(- 1, 1, 1);
        //Udptade uvs to display the texture's right part
        const uvs2 = this.stereoGeometryR.attributes.uv.array;
        for (let i = 0; i < uvs2.length; i += 2) {
            uvs2[i] *= 0.5;
            uvs2[i] += 0.5;
        }

        // left
        this.stereo2GeometryL = new THREE.SphereGeometry(500, 60, 40);
        // invert the geometry on the x-axis so that all of the faces point inward
        this.stereo2GeometryL.scale(- 1, 1, 1);
        //Udptade uvs to display the texture's left part
        const uvs3 = this.stereo2GeometryL.attributes.uv.array;
        for (let i = 0; i < uvs3.length; i += 2) {
            uvs3[i + 1] *= 0.5;
            uvs3[i + 1] += 0.5;
        }

        //right
        this.stereo2GeometryR = new THREE.SphereGeometry(500, 60, 40);
        this.stereo2GeometryR.scale(- 1, 1, 1);
        //Udptade uvs to display the texture's right part
        const uvs4 = this.stereo2GeometryR.attributes.uv.array;
        for (let i = 0; i < uvs4.length; i += 2) {
            uvs4[i + 1] *= 0.5;
        }

        //// MESHES
        //

        this.stereoMeshR = null;
        this.stereoMeshL = null;
        this.stereo2MeshR = null;
        this.stereo2MeshL = null;
        this.monoMesh = null;

        //// MATERIALS
        //

        this.stereoMatR = null;
        this.stereoMatL = null;
        this.stereoMatR = null;
        this.stereoMatL = null;
        this.stereo2MatR = null;
        this.stereo2MatL = null;
        this.stereo2MatR = null;
        this.stereo2MatL = null;
        this.monoMat = null;

        //// VIDEO
        //
        this.isVideoPlaying = false;
        this.video = null;
        this.bubble = null;
        this.videoTexture = null;

    }

    onVideoEnded(conclude) { }

    clearVideo() {
        if (this.video)
            this.video.pause();
        this.bubble = null;
        
        this.isVideoPlaying = false;

        //clean
        if (this.stereoMeshR)
            this.remove(this.stereoMeshR);
        if (this.stereoMeshL)
            this.remove(this.stereoMeshL);
        if (this.stereo2MeshR)
            this.remove(this.stereo2MeshR);
        if (this.stereo2MeshL)
            this.remove(this.stereo2MeshL);
        if (this.monoMesh)
            this.remove(this.monoMesh);
        if (this.videoTexture) {
            this.videoTexture.dispose();
            this.videoTexture = null
        }
    }

    loadVideo(videoBubble) {
        let player = this;
        this.clearVideo();
        this.bubble = videoBubble;

        this.currentRadianOffset = videoBubble.videoOffset ? videoBubble.videoOffset * (Math.PI / 180) : 0;
        this.setRotationFromEuler(new THREE.Euler(0, this.currentRadianOffset, 0, 'XYZ'));

        // video
        if (!this.video) {
            console.log("Create video element");
            this.video = document.createElement('video');
            this.video.setAttribute('crossOrigin', "anonymous");
            this.video.setAttribute('playsinline', "");
            this.video.setAttribute('style', "display:none");
            this.video.oncanplaythrough = function () {
                player.isVideoPlaying = true;
                player.video.play();
            };
            this.video.onended = function () {
                player.isVideoPlaying = false;

                let conclude = (player.bubble.getNextNode() instanceof NodeModels.EndNodeModel);
                console.log("CONCLUDE " , conclude, player.bubble)
                player.onVideoEnded(conclude);
            };
        }

        let src = "./data/data/public/default/" + videoBubble.videoUrl;

        this.video.setAttribute("src", src);
        this.video.load();
        this.videoTexture = new THREE.VideoTexture(this.video);

        const isstereo = videoBubble.layoutType == 2; // left right stereo
        const isstereo2 = videoBubble.layoutType == 1; // top down video
        if (isstereo) {
            //left
            if (!this.stereoMatL)
                this.stereoMatL = new THREE.MeshBasicMaterial();
            this.stereoMatL.map = this.videoTexture;

            if (!this.stereoMeshL) {
                this.stereoMeshL = new THREE.Mesh(this.stereoGeometryL, this.stereoMatL);
                this.stereoMeshL.rotation.y = - Math.PI / 2;
                this.stereoMeshL.layers.set(1); // display in left eye only
            }
            this.add(this.stereoMeshL);

            //right
            if (!this.stereoMatR)
                this.stereoMatR = new THREE.MeshBasicMaterial();
            this.stereoMatR.map = this.videoTexture;
            if (!this.stereoMeshR) {
                this.stereoMeshR = new THREE.Mesh(this.stereoGeometryR, this.stereoMatR);
                this.stereoMeshR.rotation.y = - Math.PI / 2;
                this.stereoMeshR.layers.set(2); // display in right eye only
            }
            this.add(this.stereoMeshR);
        }
        else if (isstereo2) {
            //left
            if (!this.stereo2MatL)
                this.stereo2MatL = new THREE.MeshBasicMaterial();
            this.stereo2MatL.map = this.videoTexture;

            if (!this.stereo2MeshL) {
                this.stereo2MeshL = new THREE.Mesh(this.stereo2GeometryL, this.stereo2MatL);
                this.stereo2MeshL.rotation.y = - Math.PI / 2;
                this.stereo2MeshL.layers.set(1); // display in left eye only
            }
            this.add(this.stereo2MeshL);

            //right
            if (!this.stereo2MatR)
                this.stereo2MatR = new THREE.MeshBasicMaterial();
            this.stereo2MatR.map = this.videoTexture;
            if (!this.stereo2MeshR) {
                this.stereo2MeshR = new THREE.Mesh(this.stereo2GeometryR, this.stereo2MatR);
                this.stereo2MeshR.rotation.y = - Math.PI / 2;
                this.stereo2MeshR.layers.set(2); // display in right eye only
            }
            this.add(this.stereo2MeshR);
        }
        else {
            //mono
            if (!this.monoMat)
                this.monoMat = new THREE.MeshBasicMaterial();
            this.monoMat.map = this.videoTexture;
            if (!this.monoMesh) {
                this.monoMesh = new THREE.Mesh(this.monoGeometry, this.monoMat);
                this.monoMesh.rotation.y = - Math.PI / 2;
            }
            this.add(this.monoMesh);
        }
    }

    pause() {
        if (!this.video.paused)
            this.video.pause();
    }

    play() {
        if(this.video.paused)
            this.video.play();
    }
}

class QuizzMenu extends VRMenu {

    constructor() {

        ////
        // Answers container

        super(null);

        this.body = new ThreeMeshUI.Block({
            width: 2.048,
            contentDirection: 'column',
            justifyContent: 'center',
            alignContent: 'center',
            padding: 0,
            borderRadius: 0,
            margin: 0,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            backgroundSize: 'stretch',
            backgroundTexture: quizzTextures.quizz_bg_body
        });

        ////
        // Current bubble

        this.bubble = null;

        ////
        // Main panel

        this.panel = new ThreeMeshUI.Block({
            fontSize: 0.075,
            fontColor: new THREE.Color(0xffffff),
            padding: 0,
            borderRadius: 0,
            backgroundOpacity: 0,
            fontFamily: textFont,
            fontTexture: textFontTexture,
        });

        ////
        // Title

        this.titleBar = new ThreeMeshUI.Block({
            fontSize: 0.06,
            width: 2.048,
            height: 0.147,
            padding: 0,
            borderRadius: 0,
            margin: 0,
            contentDirection: 'row',
            justifyContent: 'start',
            alignContent: 'center',
            backgroundOpacity: 0,
            backgroundColor: new THREE.Color(0xff0000)
        });

        this.titleBackground  = new ThreeMeshUI.Block({
            width: 0.512,
            height: 0.147,
            padding: 0.05,
            borderRadius: 0,
            margin: 0.2,
            backgroundColor: new THREE.Color(0xffffff),
            contentDirection: 'column',
            justifyContent: 'center',
            alignContent: 'left',
            backgroundOpacity: 1,
            backgroundTexture: quizzTextures.quizz_bg_header_top
        });
        this.titleBar.add(this.titleBackground);

        this.title = new ThreeMeshUI.Text({
            content: lang[currentLang]['quizz-menu-title'],
            fontFamily: titleFont,
            fontSize :0.08,
            fontTexture: titleFontTexture
        });
        this.titleBackground.add(this.title);

        ////
        // Question bar

        this.header = new ThreeMeshUI.Block({
            width: 2.048,
            height: 0.314,
            contentDirection: 'column-reverse',
            justifyContent: 'start',
            alignContent: 'center',
            padding: 0,
            borderRadius: 0,
            margin: 0,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            backgroundTexture: quizzTextures.quizz_bg_header
        });
        
        this.questionBar = new ThreeMeshUI.Block({
            width: 1.748,
            height: 0.102,
            padding: 0.1,
            borderRadius: 0,
            margin: 0.015,
            contentDirection: 'column',
            justifyContent: 'center',
            alignContent: 'left',
            fontColor: new THREE.Color(0x262626),
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            backgroundTexture: quizzTextures.question_bar_bg,
        });
        this.header.add(this.questionBar);

        this.question = new ThreeMeshUI.Text({ content: 'My question goes here' });
        this.questionBar.add(this.question);

        this.questionNoLine = new ThreeMeshUI.Block({
            width: 1.81,
            height: 0.17,
            fontColor: new THREE.Color(0xffffff),
            contentDirection: 'column',
            justifyContent: 'begin',
            alignContent: 'left',
            padding: 0,
            borderRadius: 0,
            margin: 0,
            backgroundColor: new THREE.Color(0xff00ff),
            backgroundOpacity: 0,
            offset: 0.02
        });
        this.questionBar.add(this.questionNoLine);

        // Question No
        let questionNoBackground = new ThreeMeshUI.Block({
            width: 0.090,
            height: 0.090,
            padding: 0,
            borderRadius: 0,
            margin: 0,
            contentDirection: 'column',
            justifyContent: 'center',
            alignContent: 'center',
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            backgroundTexture: quizzTextures.question_number
        });
        this.questionNoLine.add(questionNoBackground);

        this.questionNo = new ThreeMeshUI.Text({
            content: '0',
            fontFamily: textBoldFont,
            fontTexture: textBoldFontTexture,});
        questionNoBackground.add(this.questionNo);
        
        ////
        // Footer

        this.footer = new ThreeMeshUI.Block({
            width: 2.048,
            height: 0.246,
            contentDirection: 'row',
            justifyContent: 'center',
            alignContent: 'bottom',
            padding: 0.03,
            borderRadius: 0,
            margin: 0,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            backgroundTexture: quizzTextures.quizz_bg_footer
        });
        
        this.createSubmitBtn();
        this.submitMessage = new ThreeMeshUI.Text({ content: lang[currentLang]['quizz-validate'] });
        this.submitBtn.add(this.submitMessage);

        this.createHomeBtn();

        let leftfootermargin = new ThreeMeshUI.Block({
            width: 0.605,
            height: 0.105,
            margin: 0,
            backgroundOpacity: 0
        });

        let rightfootermargin = new ThreeMeshUI.Block({
            width: 0.500,
            height: 0.105,
            margin: 0,
            backgroundOpacity: 0
        });

        this.footer.add(leftfootermargin, this.submitBtn, rightfootermargin, this.homeBtn);

        ////
        // Progress bar

        this.progressLine = new ThreeMeshUI.Block({
            width: 1.748,
            height: 0.05,
            contentDirection: 'row',
            justifyContent: 'end',
            alignContent: 'bottom',
            padding: 0,
            borderRadius: 0,
            margin: 0,
            backgroundColor: new THREE.Color(0x00ffff),
            backgroundOpacity: 0
        });

        this.progressBar = new ThreeMeshUI.Block({
            width: 0.518,
            height: 0.034,
            contentDirection: 'row',
            justifyContent: 'begin',
            alignContent: 'bottom',
            padding: 0.003,
            borderRadius: 0.015,
            margin: 0,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 0.9
        });
        this.progressLine.add(this.progressBar);

        this.progress = new ThreeMeshUI.Block({
            width: 0.256,
            height: 0.028,
            padding: 0,
            borderRadius: 0.014,
            margin: 0.003,
            backgroundColor: new THREE.Color(0x00c1d8),
            backgroundOpacity: 1
        });
        this.progressBar.add(this.progress);

        this.panel.add(this.titleBar, this.header, this.body, this.footer, this.progressLine);
        this.add(this.panel);
    }

    onHomeButtonTriggered() {}

    createHomeBtn() {

        let quizzMenu = this;

        this.homeBtn = new ThreeMeshUI.Block({
            width: 0.105,
            height: 0.105,
            borderRadius: 0,
            contentDirection: 'column',
            justifyContent: 'center',
            alignContent: 'center',
            margin: 0,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            backgroundTexture: quizzTextures.btn_home_enable
        });

        // Options for component.setupState().
        // It must contain a 'state' parameter, which you will refer to with component.setState( 'name-of-the-state' ).
        let hoveredStateAttributes = {
            state: "hovered",
            attributes: {
                backgroundTexture: quizzTextures.btn_home_hover,
                offset: 0.02
            }
        };

        let idleStateAttributes = {
            state: "idle",
            attributes: {
                offset: 0.01,
                backgroundTexture: quizzTextures.btn_home_enable
            }
        };

        let selectedOptions = {
            backgroundTexture: quizzTextures.btn_home_enable,
            offset: 0.02
        };

        let selectedAttributes = {
            state: "selected",
            attributes: selectedOptions,
            onSet: function () {
                quizzMenu.onHomeButtonTriggered();
            }
        };

        // Create states for the button.
        // In the loop, we will call component.setState( 'state-name' ) when mouse hover or click
        this.homeBtn.setupState(selectedAttributes);
        this.homeBtn.setupState(hoveredStateAttributes);
        this.homeBtn.setupState(idleStateAttributes);
        
        this.interactiveObjects.push(this.homeBtn);
        this.onInteractiveContentCreated(this.homeBtn);
        
    }

    onSubmitButtonTriggered() { }

    onMenuOptionTriggered() {}

    createSubmitBtn() {

        let quizzMenu = this;

        this.submitBtn = new ThreeMeshUI.Block({
            width: 0.512,
            height: 0.105,
            borderRadius: 0,
            contentDirection: 'column',
            justifyContent: 'center',
            alignContent: 'center',
            margin: 0,
            backgroundColor: new THREE.Color(0xffffff),
            fontColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            backgroundTexture: quizzTextures.btn_enable
        });

        // Options for component.setupState().
        // It must contain a 'state' parameter, which you will refer to with component.setState( 'name-of-the-state' ).
        let hoveredStateAttributes = {
            state: "hovered",
            attributes: {
                backgroundTexture: quizzTextures.btn_hover,
                fontColor: new THREE.Color(0x00c1d8),
                offset: 0.02
            }
        };

        let idleStateAttributes = {
            state: "idle",
            attributes: {
                offset: 0.01,
                fontColor: new THREE.Color(0xffffff),
                backgroundTexture: quizzTextures.btn_enable
            }
        };

        let selectedOptions = {
            backgroundTexture: quizzTextures.btn_enable,
            fontColor: new THREE.Color(0xffffff),
            offset: 0.02
        };

        let selectedAttributes = {
            state: "selected",
            attributes: selectedOptions,
            onSet: function () {
                quizzMenu.onSubmitButtonTriggered();
            }
        };

        // Create states for the button.
        // In the loop, we will call component.setState( 'state-name' ) when mouse hover or click
        this.submitBtn.setupState(selectedAttributes);
        this.submitBtn.setupState(hoveredStateAttributes);
        this.submitBtn.setupState(idleStateAttributes);

        this.interactiveObjects.push(this.submitBtn);
        this.onInteractiveContentCreated(this.submitBtn);
    }

    hideSubmitButton() {
        this.submitBtn.visible = false;
    }

    displaySubmitButton() {
        this.submitBtn.visible = true;
    }

    createOption(quizzOption) {

        let bubble = this.bubble;

        let width = bubble.displayAsPictures ? 0.384 : 1.536;
        let height = bubble.displayAsPictures ? 0.60225 : 0.099;

        let texture_enable = bubble.displayAsPictures ? quizzTextures.btn_img_answer_enable : quizzTextures.btn_answer_enable;
        let texture_hover = bubble.displayAsPictures ? quizzTextures.btn_img_answer_hover : quizzTextures.btn_answer_hovere;
        let texture_on = bubble.displayAsPictures ? quizzTextures.btn_img_answer_on : quizzTextures.btn_answer_on;

        //CARD

        let buttonOptions = {
            width: width,
            height: height,
            borderRadius: 0,
            contentDirection: 'column',
            justifyContent: 'center',
            alignContent: 'center',
            margin: 0.018,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            backgroundTexture: quizzOption.selected ? texture_on : texture_enable
        };

        let card = new ThreeMeshUI.Block(buttonOptions);

        // Options for component.setupState().
        // It must contain a 'state' parameter, which you will refer to with component.setState( 'name-of-the-state' ).
        let hoveredStateAttributes = {
            state: "hovered",
            attributes: {
                backgroundTexture: quizzOption.selected ? texture_on : texture_hover,
                backgroundColor: new THREE.Color(0xffffff),
                fontColor: new THREE.Color(0x262626),
                backgroundOpacity: 1,
                offset: 0.05
            }
        };

        let idleStateAttributes = {
            state: "idle",
            attributes: {
                offset: 0.01,
                fontColor: quizzOption.selected ? new THREE.Color(0x262626) : new THREE.Color(0xffffff),
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                backgroundTexture: quizzOption.selected ? texture_on : texture_enable
            }
        };

        let selectedOptions = {
            backgroundTexture: quizzOption.selected ? texture_enable : texture_on,
            fontColor: new THREE.Color(0x262626),
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            offset: 0.05
        };

        let quizzMenu = this;

        let selectedAttributes = {
            state: "selected",
            attributes: selectedOptions,
            onSet: function () {
                quizzOption.selected = !quizzOption.selected;
                bubble.answer = quizzOption.selected ? quizzOption : null;
                for (let i = 0; i < bubble.answers.length; i++) {
                    if (bubble.answers[i] !== quizzOption)
                        bubble.answers[i].selected = false;
                }

                if (quizzOption.isDirectLink) {
                    quizzMenu.onMenuOptionTriggered();
                }
            }
        };

        quizzOption.valueChanged = function (value) {
            hoveredStateAttributes.attributes.backgroundTexture = value ? texture_on : texture_hover;
            idleStateAttributes.attributes.backgroundTexture = value ? texture_on : texture_enable;
            idleStateAttributes.attributes.fontColor = value ? new THREE.Color(0x262626) : new THREE.Color(0xffffff);
            selectedOptions.backgroundTexture = value ? texture_enable : texture_on;
            selectedOptions.fontColor = value ? new THREE.Color(0xffffff) : new THREE.Color(0x262626);
            card.setupState(idleStateAttributes);
            card.setupState(hoveredStateAttributes);
            card.setupState(selectedOptions);
            card.set({ backgroundTexture: value ? texture_on : texture_enable });
            card.set({ fontColor: value ? new THREE.Color(0x262626) : new THREE.Color(0xffffff) });
        };

        // Create states for the button.
        // In the loop, we will call component.setState( 'state-name' ) when mouse hover or click
        card.setupState(selectedAttributes);
        card.setupState(hoveredStateAttributes);
        card.setupState(idleStateAttributes);

        this.container.add(card);
        this.interactiveObjects.push(card);
        this.contents.push(card);
        this.onInteractiveContentCreated(card);

        if (bubble.displayAsPictures) {

            // PICTURE
            let picture = new ThreeMeshUI.Block({
                height: 0.360,
                width: 0.360,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                offset: 0.001
            });
            card.add(picture);

            new THREE.TextureLoader().load(quizzOption.picture ? "./data/data/private/default/" + quizzOption.picture : "", (texture) => {
                picture.set({
                    backgroundTexture: texture
                });
            });
            // ANSWER
            let caption = new ThreeMeshUI.Block({
                height: 0.22225,
                width: 0.360,
                alignContent: "center",
                justifyContent: "center",
                backgroundColor: new THREE.Color(0xff4444),
                backgroundOpacity: 0,
                offset: 0.001
            });
            caption.add(
                new ThreeMeshUI.Text({ content: quizzOption.text })
            );
            card.add(caption);

        }
        else {
            card.add(
                new ThreeMeshUI.Text({ content: quizzOption.text })
            );
        }
    }

    createCorrection(quizzOption) {

        let bubble = this.bubble;

        let width = bubble.displayAsPictures ? 0.384 : 1.536;
        let height = bubble.displayAsPictures ? 0.60225 : 0.099;
        let fontOpacity = 1;

        let texture = null;
        let signTexture = null;

        if (quizzOption.valid) {
            texture = bubble.displayAsPictures ? quizzTextures.btn_img_answer_true : quizzTextures.btn_answer_true;
            signTexture = quizzTextures.quizz_true;
        }
        else if (quizzOption.selected) {
            texture = bubble.displayAsPictures ? quizzTextures.btn_img_answer_false : quizzTextures.btn_answer_false;
            signTexture = quizzTextures.quizz_false;
        }
        else {
            texture = bubble.displayAsPictures ? quizzTextures.btn_img_answer_disable : quizzTextures.btn_answer_disable;
            fontOpacity = 0.15;
        }

        //CARD

        let card = new ThreeMeshUI.Block({
            width: width,
            height: height,
            borderRadius: 0,
            contentDirection: 'column',
            justifyContent: 'center',
            alignContent: 'center',
            margin: 0.018,
            fontColor: new THREE.Color(0x262626),
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            backgroundTexture: texture,
            fontOpacity: fontOpacity
        });
        
        this.container.add(card);
        this.contents.push(card);

        if (bubble.displayAsPictures) {

            // PICTURE
            let picture = new ThreeMeshUI.Block({
                height: 0.360,
                width: 0.360,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                offset: 0.001
            });
            card.add(picture);
            new THREE.TextureLoader().load(quizzOption.picture ? "./data/data/private/default/" + quizzOption.picture : "", (texture) => {
                picture.set({
                    backgroundTexture: texture
                });
            });
            // ANSWER
            let caption = new ThreeMeshUI.Block({
                height: 0.22225,
                width: 0.360,
                alignContent: "center",
                justifyContent: "center",
                backgroundColor: new THREE.Color(0xff4444),
                backgroundOpacity: 0,
                offset: 0.001
            });
            caption.add(
                new ThreeMeshUI.Text({ content: quizzOption.text })
            );
            card.add(caption);

            // SIGN
            if (signTexture) {
                let sign = new ThreeMeshUI.Block({
                    height: 0.22225,
                    width: 0.360,
                    margin: 0,
                    padding: 0.005,
                    contentDirection: "row",
                    alignContent: "bottom",
                    justifyContent: "end",
                    backgroundColor: new THREE.Color(0xff4444),
                    backgroundOpacity: 0,
                    offset: 0.002
                });

                sign.add(
                    new ThreeMeshUI.Block({
                        height: 0.07,
                        width: 0.07,
                        margin: 0,
                        backgroundColor: new THREE.Color(0xffffff),
                        backgroundOpacity: 1,
                        backgroundTexture: signTexture
                    })
                );
                caption.add(sign);
            }
        }
        else {
            card.add(
                new ThreeMeshUI.Text({ content: quizzOption.text })
            );

            // SIGN
            if (signTexture) {
                let sign = new ThreeMeshUI.Block({
                    height: 0.099,
                    width: 1.65,
                    margin: 0,
                    padding: 0.005,
                    contentDirection: "row",
                    alignContent: "bottom",
                    justifyContent: "end",
                    backgroundColor: new THREE.Color(0xff4444),
                    backgroundOpacity: 0,
                    offset: 0.002
                });

                sign.add(
                    new ThreeMeshUI.Block({
                        height: 0.1,
                        width: 0.1,
                        margin: 0.02,
                        backgroundColor: new THREE.Color(0xffffff),
                        backgroundOpacity: 1,
                        backgroundTexture: signTexture
                    })
                );
                card.add(sign);
            }
        }
    }

    clear() {
        super.clear();
        this.bubble = null;

        if (this.container) {
            this.body.remove(this.container);
        }
        this.container = null;

        this.titleBar.remove(this.titleBackground);
        this.title.set({ content: '' });
        
        this.question.set({ content: '' });
        
        this.questionBar.remove(this.questionNoLine);
        this.questionNo.set({ content: '' });
        
        this.progressLine.remove(this.progressBar);
        this.progress.set({ width: 0.002 });
    }

    displayBubble( bubble, isCorrection = false ) {
        this.clear();
        this.bubble = bubble;
        
        let containerParams = {
            contentDirection: bubble.displayAsPictures ? 'row' : 'column',
            justifyContent: 'center',
            alignContent: 'center',
            padding: 0,
            borderRadius: 0,
            margin: 0,
            backgroundColor: new THREE.Color(0xff0000),
            backgroundOpacity: 0
        };

        if (bubble.displayAsPictures) {
            containerParams.height = 0.650;
            this.container = new ThreeMeshUI.Block(containerParams);
            this.body.add(this.container);
        } else {
            containerParams.width = 2.048;
            this.container = new ThreeMeshUI.Block(containerParams);
            this.body.add(this.container);
        }

        this.question.set({ content: bubble.text });

        if (bubble.title) {
            this.titleBar.add(this.titleBackground);
            this.title.set({ content: bubble.title });
        }

        if (bubble.number) {
            this.questionBar.add(this.questionNoLine);
            this.questionNo.set({ content: bubble.number });
        }

        if (bubble.answers) {
            for (let i = 0; i < bubble.answers.length; i++) {
                if (isCorrection)
                    this.createCorrection(bubble.answers[i]);
                else
                    this.createOption(bubble.answers[i]);
            }
        }
        
        this.interactiveObjects.push(this.submitBtn);
        this.onInteractiveContentCreated(this.submitBtn);

        if (bubble.validationLabel && bubble.validationLabel.length > 0) {
            this.submitMessage.set({ content: bubble.validationLabel });
        } else {
            this.submitMessage.set({ content: isCorrection ? lang[currentLang]['quizz-next'] : lang[currentLang]['quizz-validate'] });
        }

        if (bubble.displayProgress) {
            this.progressLine.add(this.progressBar);
            this.progress.set({ width: bubble.progress * 0.512 });
        }
        
        this.interactiveObjects.push(this.homeBtn);
        this.onInteractiveContentCreated(this.homeBtn);

        this.container.set(this.containerParams);
        this.panel.update(true, true, true);


        if (bubble.isSimpleMenu) {
            this.hideSubmitButton();
        } else {
            this.displaySubmitButton();
        }
        /*
        this.number = options && options.number ? option.number : null;
        this.progress = options && options.progress ? option.progress : null;
        */
    }
    
}

class StoryPlayer extends VRMenu {

    constructor(camera, goBackHomeCallback, onStoryFinishedCallback, options = {}) {
        super(null);

        this.camera = camera;

        //Parameters & options
        this.story = options && options.story ? options.story : null;
        this.minimumScore = options && options.minimumScore ? options.minimumScore : null;
        this.canReplay = options && options.canReplay ? options.canReplay : true;
        //State
        this.paused = false;
        this.menuDisplayed = false;
        //Videos
        let self = this;
        this.videoStack = [];
        this.videoPlayer = new VR360Player();
        this.videoPlayer.onVideoEnded = function (conclude) {
            self.videoLoaded = false;
            self.contentEnded();
            if (conclude) {
                self.onStoryEnded(false);
            }
        };
        this.add(this.videoPlayer);

        this.videoPauseMenu = null;
        this.videoPauseBtn = null;
        this.videoPlayBtn = null;
        this.videoHomeBtn = null;
        this.videoMuteBtn = null;
        this.videoMenu = null;
        this.videoTitle = null;
        this.videoDuration = null;
        this.createVideoPauseMenu();
        this.createVideoMenu();
        //Quizz
        this.bubbleStack = [];
        this.quizzDisplayed = false;
        this.quizzMenu = null;
        this.createQuizzMenu(goBackHomeCallback);
        this.nbQuizzBubbles = 0;
        this.nbGoodAnswers = 0;
        //Score panel
        this.scorePanel = null;
        this.scoreTopText = null;
        this.scoreBottomText = null;
        this.scoreHomeBtn = null;
        this.scoreNextBtn = null;
        this.scoreReplayBtn = null;
        this.scoreCaption = null;
        this.scoreBody = null;
        this.scoreText = null;
        this.createScorePanel();

        this.scoreDisplayType = 0;

        this.onStoryFinishedCallback = onStoryFinishedCallback;
    }

    clear() {
        //video
        this.videoLoaded = false;
        this.paused = false;
        this.videoStack = [];
        this.videoPlayer.clearVideo();
        this.hidePauseMenu();
        this.hideVideoMenu();
        this.hideQuizzMenu();
        this.hideScorePanel();
        //quizz
        this.bubbleStack = [];
        this.nbQuizzBubbles = 0;
        this.nbGoodAnswers = 0;
    }

    onStoryEnded() { }

    onContentStackEmpty() { }

    contentEnded() {
        if (this.videoStack.length === 0) {
            this.hidePauseMenu();
            this.hideVideoMenu();

            //TODO display Quizz if needed.
            if (this.bubbleStack.length > 0 && !this.videoPlayer.isVideoPlaying && !this.videoLoaded) {
                let bubble = this.bubbleStack[0];
                ArrayUtils.remove(this.bubbleStack, bubble);
                this.displayQuizz(bubble);
            }

            //TODO Else display replay/next menu if needed

            //Else hide any menu and wait instruction
            else {
                this.hideQuizzMenu();
                this.onContentStackEmpty();
            }
        }
        else {
            let bubble = this.videoStack[0];
            ArrayUtils.remove(this.videoStack, bubble);
            this.videoLoaded = true; 
            this.videoPlayer.loadVideo(bubble);
        }

    }

    addVideo(videoNode) {
        if (this.videoLoaded || this.menuDisplayed || this.paused || this.videoPlayer.isVideoPlaying || this.videoStack.length > 0 || this.quizzDisplayed) {
            this.videoStack.push(videoNode);
        }
        else {
            this.videoLoaded = true;
            this.videoPlayer.loadVideo(videoNode);
            this.showPauseMenu();
        }
    }

    showPauseMenu() {
        this.add(this.videoPauseMenu);
        this.interactiveObjects.push(this.videoPauseBtn);
        this.onInteractiveContentCreated(this.videoPauseBtn);

        this.lookAtCamera();
    }

    hidePauseMenu() {
        this.remove(this.videoPauseMenu);
        ArrayUtils.remove(this.interactiveObjects, this.videoPauseBtn);
        this.onInteractiveContentRemoved(this.videoPauseBtn);
    }

    createVideoPauseMenu() {
        this.videoPauseMenu = new ThreeMeshUI.Block({
            width: 0.184,
            height: 0.223,
            fontSize: 0.15,
            justifyContent: 'start',
            alignContent:'center',
            padding: 0,
            borderRadius: 0,
            contentDirection: 'column',
            backgroundColor: new THREE.Color(0xffffff),
            backgroundTexture: videoTextures.player_mini_bg,
            backgroundOpacity: 1,
            fontFamily: textFont,
            fontTexture: textFontTexture,
        });
        //remove top space
        this.videoPauseMenu.add(new ThreeMeshUI.Block({
            width: 0.174,
            height: 0.03,
            borderRadius: 0,
            backgroundColor: new THREE.Color(0xff0000),
            backgroundOpacity: 0
        }));

        let center = new ThreeMeshUI.Block({
            width: 0.184,
            height: 0.155,
            justifyContent: 'center',
            alignContent: 'center',
            borderRadius: 0,
            backgroundColor: new THREE.Color(0x00ff00),
            backgroundOpacity: 0
        });

        this.videoPauseMenu.position.set(0, -0.51, -1);
        this.videoPauseMenu.scale.set(0.66, 0.66, 0.66);
        //this.videoPauseMenu.rotation.set(-Math.PI / 6, 0, 0);

        this.createVideoPauseBtn();
        center.add(this.videoPauseBtn);
        this.videoPauseMenu.add(center);
    }

    createVideoPauseBtn() {
        let self = this;
        let videoPlayer = this.videoPlayer;
        let pauseBtn = new ThreeMeshUI.Block({
            width: 0.096,
            height: 0.096,
            borderRadius: 0,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundTexture: videoTextures.btn_pause_enable,
            backgroundOpacity: 1,
            offset: 0.01
        });

        // Options for component.setupState().
        // It must contain a 'state' parameter, which you will refer to with component.setState( 'name-of-the-state' ).
        const hoveredStateAttributes = {
            state: "hovered",
            attributes: {
                backgroundTexture: videoTextures.btn_pause_hover,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                offset: 0.01
            }
        };

        const idleStateAttributes = {
            state: "idle",
            attributes: {
                offset: 0.01,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                backgroundTexture: videoTextures.btn_pause_enable
            }
        };

        const selectedAttributes = {
            backgroundTexture: videoTextures.btn_pause_enable,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            offset: 0.01
        };

        // Create states for the button.
        // In the loop, we will call component.setState( 'state-name' ) when mouse hover or click
        pauseBtn.setupState({
            state: "selected",
            attributes: selectedAttributes,
            onSet: () => {

                this.paused = false;
                if (!videoPlayer || !videoPlayer.video)
                    return;
                videoPlayer.pause();
                self.hidePauseMenu();
                self.showVideoMenu();

            }
        });
        pauseBtn.setupState(hoveredStateAttributes);
        pauseBtn.setupState(idleStateAttributes);
        this.videoPauseBtn =  pauseBtn;
    }
    
    showVideoMenu() {
        this.add(this.videoMenu);
        this.interactiveObjects.push(this.videoPlayBtn);
        this.interactiveObjects.push(this.videoHomeBtn);
        this.interactiveObjects.push(this.videoMuteBtn);
        this.onInteractiveContentCreated(this.videoPlayBtn);
        this.onInteractiveContentCreated(this.videoHomeBtn);
        this.onInteractiveContentCreated(this.videoMuteBtn);
        if (this.videoPlayer.video) {
            var d = this.videoPlayer.video.duration;
            var sec = Math.round(d) % 60;
            var min = (Math.round(d) - sec) / 60;
            var dstring = min + ":" + (sec > 9 ? sec : "0" + sec);
            var filename = this.videoPlayer.bubble.title;
            this.videoTitle.set({ content: filename });
            this.videoDuration.set({ content: dstring });
        }

        this.lookAtCamera();
    }

    hideVideoMenu() {
        this.remove(this.videoMenu);
        ArrayUtils.remove(this.interactiveObjects, this.videoPlayBtn);
        this.onInteractiveContentRemoved(this.videoPlayBtn);
        ArrayUtils.remove(this.interactiveObjects, this.videoHomeBtn);
        this.onInteractiveContentRemoved(this.videoHomeBtn);
        ArrayUtils.remove(this.interactiveObjects, this.videoMuteBtn);
        this.onInteractiveContentRemoved(this.videoMuteBtn);
    }

    createVideoMenu() {
        this.videoMenu = new ThreeMeshUI.Block({
            width: 0.512,
            height: 0.184,
            fontSize: 0.04,
            justifyContent: 'start',
            alignContent: 'center',
            padding: 0,
            margin:0,
            borderRadius: 0,
            contentDirection: 'column',
            backgroundColor: new THREE.Color(0xffffff),
            fontColor: new THREE.Color(0x212121),
            backgroundTexture: videoTextures.player_big_bg,
            backgroundOpacity: 1,
            fontFamily: textFont,
            fontTexture: textFontTexture,
        });

        this.videoMenu.position.set(0, -0.5, -1);
        //this.videoMenu.rotation.set(-Math.PI / 6, 0, 0);
        
        //remove top space
        let header = new ThreeMeshUI.Block({
            width: 0.512,
            height: 0.035,
            margin: 0,
            padding:0,
            borderRadius: 0,
            justifyContent: 'center',
            alignContent: 'center',
            contentDirection: 'row',
            backgroundColor: new THREE.Color(0xff0000),
            backgroundOpacity: 0
        });

        let leftH = new ThreeMeshUI.Block({
            margin: 0,
            pagging: 0,
            width: 0.400,
            height: 0.04,
            borderRadius: 0,
            justifyContent: 'center',
            alignContent: 'center',
            contentDirection: 'row',
            backgroundOpacity: 0
        });
        this.videoTitle = new ThreeMeshUI.Text({ content: "La savane ronflante" });
        leftH.add(this.videoTitle);
        header.add(leftH);

        let rightH = new ThreeMeshUI.Block({
            margin: 0,
            pagging: 0,
            width: 0.104,
            height: 0.04,
            borderRadius: 0,
            justifyContent: 'center',
            alignContent: 'center',
            contentDirection: 'row',
            backgroundOpacity: 0
        });
        this.videoDuration = new ThreeMeshUI.Text({ content: "8:56" });
        rightH.add(this.videoDuration);
        header.add(rightH);

        this.videoMenu.add(header);

        let main = new ThreeMeshUI.Block({
            width: 0.512,
            height: 0.110,
            margin: 0.01,
            pagging: 0,
            borderRadius: 0,
            justifyContent: 'center',
            alignContent: 'center',
            contentDirection: 'row',
            backgroundColor: new THREE.Color(0x00ff00),
            backgroundOpacity: 0
        });

        this.createVideoHomeBtn();
        main.add(this.videoHomeBtn);

        this.createVideoPlayBtn();
        main.add(this.videoPlayBtn);

        this.createVideoMuteBtn();
        main.add(this.videoMuteBtn);

        this.videoMenu.add(main);

    }

    createVideoPlayBtn() {
        let self = this;
        let videoPlayer = this.videoPlayer;

        let playBtn = new ThreeMeshUI.Block({
            width: 0.064,
            height: 0.064,
            margin: 0.04,
            borderRadius: 0,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundTexture: videoTextures.btn_play_enable,
            backgroundOpacity: 1,
            offset: 0.01
        });


        // Options for component.setupState().
        // It must contain a 'state' parameter, which you will refer to with component.setState( 'name-of-the-state' ).
        const hoveredStateAttributes = {
            state: "hovered",
            attributes: {
                backgroundTexture: videoTextures.btn_play_hover,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                offset: 0.01
            }
        };

        const idleStateAttributes = {
            state: "idle",
            attributes: {
                offset: 0.01,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                backgroundTexture: videoTextures.btn_play_enable
            }
        };

        const selectedAttributes = {
            backgroundTexture: videoTextures.btn_play_enable,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            offset: 0.01
        };

        // Create states for the button.
        // In the loop, we will call component.setState( 'state-name' ) when mouse hover or click
        playBtn.setupState({
            state: "selected",
            attributes: selectedAttributes,
            onSet: () => {
                this.paused = false;
                if (!videoPlayer || !videoPlayer.video)
                    return;
                videoPlayer.play();
                self.hideVideoMenu();
                self.showPauseMenu();
            }
        });
        playBtn.setupState(hoveredStateAttributes);
        playBtn.setupState(idleStateAttributes);


        this.videoPlayBtn = playBtn;
    }

    createVideoHomeBtn() {
        let self = this;

        let homeBtn = new ThreeMeshUI.Block({
            width: 0.064,
            height: 0.064,
            margin: 0.04,
            borderRadius: 0,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundTexture: videoTextures.btn_home_enable,
            backgroundOpacity: 1,
            offset: 0.01
        });


        // Options for component.setupState().
        // It must contain a 'state' parameter, which you will refer to with component.setState( 'name-of-the-state' ).
        const hoveredStateAttributes = {
            state: "hovered",
            attributes: {
                backgroundTexture: videoTextures.btn_home_hover,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                offset: 0.01
            }
        };

        const idleStateAttributes = {
            state: "idle",
            attributes: {
                offset: 0.01,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                backgroundTexture: videoTextures.btn_home_enable
            }
        };

        const selectedAttributes = {
            backgroundTexture: videoTextures.btn_home_enable,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            offset: 0.01
        };

        // Create states for the button.
        // In the loop, we will call component.setState( 'state-name' ) when mouse hover or click
        homeBtn.setupState({
            state: "selected",
            attributes: selectedAttributes,
            onSet: () => {
                self.clear();
                self.onStoryEnded(false);
            }
        });
        homeBtn.setupState(hoveredStateAttributes);
        homeBtn.setupState(idleStateAttributes);


        this.videoHomeBtn = homeBtn;
    }
    
    createVideoMuteBtn() {
        let self = this;
        let videoPlayer = this.videoPlayer;

        let muteBtn = new ThreeMeshUI.Block({
            width: 0.064,
            height: 0.064,
            margin: 0.04,
            borderRadius: 0,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundTexture: videoTextures.btn_sound_enable,
            backgroundOpacity: 1,
            offset: 0.01
        });


        // Options for component.setupState().
        // It must contain a 'state' parameter, which you will refer to with component.setState( 'name-of-the-state' ).
        const hoveredStateAttributes = {
            state: "hovered",
            attributes: {
                backgroundTexture: videoTextures.btn_sound_hover,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                offset: 0.01
            }
        };

        const idleStateAttributes = {
            state: "idle",
            attributes: {
                offset: 0.01,
                backgroundColor: new THREE.Color(0xffffff),
                backgroundOpacity: 1,
                backgroundTexture: videoTextures.btn_sound_enable
            }
        };

        const selectedAttributes = {
            backgroundTexture: videoTextures.btn_sound_enable,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            offset: 0.01
        };

        // Create states for the button.
        // In the loop, we will call component.setState( 'state-name' ) when mouse hover or click
        muteBtn.setupState({
            state: "selected",
            attributes: selectedAttributes,
            onSet: () => {
                if (!videoPlayer || !videoPlayer.video)
                    return;
                videoPlayer.video.muted = !videoPlayer.video.muted;
            }
        });
        muteBtn.setupState(hoveredStateAttributes);
        muteBtn.setupState(idleStateAttributes);
        
        this.videoMuteBtn = muteBtn;
    }

    createQuizzMenu(goBackHomeCallback) {
        let player = this;
        this.quizzMenu = new QuizzMenu();
        this.quizzMenu.position.set(0, 0, -1.5);
        this.quizzMenu.onInteractiveContentCreated = function (content) { player.onInteractiveContentCreated(content); };
        this.quizzMenu.onInteractiveContentRemoved = function (content) { player.onInteractiveContentRemoved(content); };
        this.quizzMenu.onHomeButtonTriggered = function () { goBackHomeCallback() };

    }

    onQuizzOptionSelected(bubble,option) { }

    addQuizzBubble(bubble) {
        if (bubble.answers && bubble.answers.length > 0 && bubble.displayCorrection)
            this.nbQuizzBubbles = this.nbQuizzBubbles + 1;

        if (this.videoLoaded || this.menuDisplayed || this.paused || this.videoPlayer.isVideoPlaying || this.videoStack.length > 0 || this.quizzDisplayed) {
            this.bubbleStack.push(bubble);
        }
        else {
            this.displayQuizz(bubble);
        }
    }

    hideQuizzMenu() {
        this.quizzMenu.clear();
        this.remove(this.quizzMenu);
        this.quizzDisplayed = false;
    }
    
    displayQuizzCorrection(bubble) {
        let player = this;
        this.hidePauseMenu();
        this.hideVideoMenu();
        this.quizzMenu.onSubmitButtonTriggered = function () {
            player.hideQuizzMenu();
            player.contentEnded();
            player.onQuizzOptionSelected(bubble, bubble._answer.quizzOptionModel);
        };
        this.quizzDisplayed = true;
        this.quizzMenu.displayBubble(bubble, true);
        this.add(this.quizzMenu);

        this.lookAtCamera();
    }

    displayQuizz(bubble) {
        let player = this;
        let correction = bubble.displayCorrection;
        this.hidePauseMenu();
        this.hideVideoMenu();
        this.quizzMenu.onSubmitButtonTriggered = function () {
            if (!bubble._answer)
                return;
            if (correction) {
                player.checkAnswers(bubble);
                player.displayQuizzCorrection(bubble);
            }
            else {
                player.hideQuizzMenu();
                player.contentEnded();
                player.onQuizzOptionSelected(bubble, bubble._answer.quizzOptionModel);
            }
        };
        this.quizzMenu.onMenuOptionTriggered = function () {
            player.hideQuizzMenu();
            player.contentEnded();
            player.onQuizzOptionSelected(bubble, bubble._answer.quizzOptionModel);
        }
        this.quizzDisplayed = true;
        this.quizzMenu.displayBubble(bubble, false);
        this.add(this.quizzMenu);

        this.lookAtCamera();
    }

    checkAnswers(bubble) {
        if (bubble.answers && bubble.answers.length > 0) {
            let valid = true;
            let option = null;
            for (let i = 0; i < bubble.answers.length; i++) {
                option = bubble.answers[i];
                if (option.valid !== option.selected)
                    valid = false;
            }
            if (valid)
                this.nbGoodAnswers = this.nbGoodAnswers + 1;
        }
    }

    createScorePanel() {

        this.scorePanel = new ThreeMeshUI.Block({
            width:1.024,
            borderRadius: 0,
            fontSize:0.1,
            contentDirection: 'column',
            justifyContent: 'center',
            alignContent: 'center',
            margin: 0.018,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 0,
            fontFamily: textFont,
            fontTexture: textFontTexture,
        });
        this.scorePanel.position.set(0, 0, -1.6);
        
        let header = new ThreeMeshUI.Block({
            width: 1.024,
            height: 0.314,
            contentDirection: 'column-reverse',
            justifyContent: 'start',
            alignContent: 'center',
            padding: 0,
            borderRadius: 0,
            margin: 0,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            backgroundSize: 'stretch',
            backgroundTexture: quizzTextures.quizz_bg_header
        });
        
        let body = new ThreeMeshUI.Block({
            width: 1.024,
            height: 0.743,
            contentDirection: 'column',
            justifyContent: 'start',
            alignContent: 'center',
            padding: 0,
            borderRadius: 0,
            margin: 0,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            backgroundSize: 'stretch',
            backgroundTexture: quizzTextures.quizz_bg_body,
            fontColor: new THREE.Color(0x262626),
            fontFamily: textFont,
            fontTexture: textFontTexture,
        });
        this.scoreBody = body;

        let scoreTextContainer = new ThreeMeshUI.Block({
            width: 0.512,
            height: 0.20,
            contentDirection: 'column',
            justifyContent: 'center',
            alignContent: 'center',
            padding: 0,
            borderRadius: 0,
            margin: 0,
            backgroundOpacity: 0
        });
        body.add(scoreTextContainer);
        this.scoreText = new ThreeMeshUI.Text({
            content: lang[currentLang]['story-completed'],
            fontFamily: textFont,
            fontTexture: textFontTexture
        });
        scoreTextContainer.add(this.scoreText);

        this.scoreCaption = new ThreeMeshUI.Block({
            width: 0.512,
            height: 0.512,
            contentDirection: 'column',
            justifyContent: 'center',
            alignContent: 'center',
            padding: 0,
            borderRadius: 0,
            margin: 0,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            backgroundSize: 'stretch',
            backgroundTexture: quizzTextures.score_display
        });
        body.add(this.scoreCaption);

        let space = new ThreeMeshUI.Block({
            width: 0.512,
            height: 0.025,
            contentDirection: 'column',
            justifyContent: 'center',
            alignContent: 'center',
            padding: 0,
            borderRadius: 0,
            margin: 0,
            backgroundOpacity: 0
        });
        body.add(space);

        let footer = new ThreeMeshUI.Block({
            width: 1.024,
            height: 0.246,
            contentDirection: 'row',
            justifyContent: 'center',
            alignContent: 'bottom',
            padding: 0.03,
            borderRadius: 0,
            margin: 0,
            backgroundColor: new THREE.Color(0xffffff),
            backgroundOpacity: 1,
            backgroundSize: 'stretch',
            backgroundTexture: quizzTextures.quizz_bg_footer
        });

        this.scorePanel.add(header, body, footer);

        let scoreTop = new ThreeMeshUI.Block({
            width: 0.256,
            height: 0.15,
            contentDirection: 'column',
            justifyContent: 'center',
            alignContent: 'center',
            padding: 0,
            borderRadius: 0,
            margin: 0,
            backgroundColor: new THREE.Color(0xffff00),
            backgroundOpacity: 0
        });
        this.scoreCaption.add(scoreTop);
        this.scoreTopText = new ThreeMeshUI.Text({ content: '' });
        scoreTop.add(this.scoreTopText);

        let scoreBottom = new ThreeMeshUI.Block({
            width: 0.256,
            height: 0.15,
            contentDirection: 'column',
            justifyContent: 'center',
            alignContent: 'center',
            padding: 0,
            borderRadius: 0,
            margin: 0,
            backgroundColor: new THREE.Color(0xff00ff),
            backgroundOpacity: 0
        });
        this.scoreCaption.add(scoreBottom);
        this.scoreBottomText = new ThreeMeshUI.Text({ content: '' });
        scoreBottom.add(this.scoreBottomText);

        this.scoreHomeBtn = null;
        this.scoreNextBtn = null;
        this.scoreReplayBtn = null;
    }

    hideScorePanel() {

        this.remove(this.scorePanel);
    }

    conclude() {
        this.hidePauseMenu();
        this.hideQuizzMenu();
        this.hideVideoMenu();

        let computedScore = 100;

        if (this.nbQuizzBubbles > 0) {
            computedScore = Math.round((this.nbGoodAnswers / this.nbQuizzBubbles) * 100);
            switch (this.scoreDisplayType) {
                case 0:
                    this.scoreBody.add(this.scoreCaption);
                    this.scoreTopText.set({ content: '' + this.nbGoodAnswers });
                    this.scoreBottomText.set({ content: '' + this.nbQuizzBubbles });
                    break;
                case 1:
                    this.scoreBody.add(this.scoreCaption);
                    this.scoreTopText.set({ content: '' + computedScore });
                    this.scoreBottomText.set({ content: "%"});
                    break;
                case 2:
                    this.scoreBody.remove(this.scoreCaption);
                    break;
                default:
                    console.log("Internal error");
            }

        } else {
            this.scoreBody.remove(this.scoreCaption);
        }

        if (computedScore >= this.story.model.requiredScore){
            this.scoreText.set({ content: lang[currentLang]['story-completed'] });
        } else {
            this.scoreText.set({ content: lang[currentLang]['story-fail'] });
        }

        this.onStoryFinishedCallback(this.story, computedScore);      

        this.add(this.scorePanel);
    }

    lookAtCamera() {
        let currentVideoOffset = this.videoPlayer.currentRadianOffset;

        let rotation = new THREE.Euler(0, this.camera.rotation.y, 0, 'XYZ');
        let antiRotation = new THREE.Euler(0, -this.camera.rotation.y - currentVideoOffset, 0, 'XYZ');

        this.setRotationFromEuler(rotation);
        this.videoPlayer.setRotationFromEuler(antiRotation);
    }
}



export {
    QuizzMenu,
    homeScene,
    loadAssets,
    Story, StoriesCarousel, TextBubble, QuizzOption, QuizzBubble, StoryPlayer, VR360Player
};