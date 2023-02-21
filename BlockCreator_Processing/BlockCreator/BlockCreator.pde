color type;
String Name;
String ComponentName;
ArrayList<Connector> inputs;
ArrayList<Connector> outputs;
int midDistance;
int Namepadding;
int Connectionpadding;
int ConnectionOffset;
int spacing;
int nameSize;
int componentNameSize;
int connectionSize;
int conectorDistance;
boolean leftCarry;
boolean rightCarry;
int ofx = 0;
int ofy = 0;

PImage Top_Left;
PImage Top_Right;
PImage Top_Mid;
PImage Bottom_Left;
PImage Bottom_Right;
PImage Mid;
PImage Bottom_Mid;
PImage Carry_Left;
PImage Carry_Right;
PImage Carry_Left_Mid;
PImage Carry_Right_Mid;
PImage Carry_Left_None;
PImage Carry_Right_None;


PGraphics block;

void init() {
  Name = "Move";
  ComponentName = "OmiDirectionalWheels";
  type = BlockType.Component;

  leftCarry = true;
  rightCarry = true;

  inputs.add(new Connector("North",ConnectorType.Bool));
  inputs.add(new Connector("South",ConnectorType.Bool));
  inputs.add(new Connector("West",ConnectorType.Bool));
  inputs.add(new Connector("East",ConnectorType.Bool));
  //inputs.add(new Connector("",ConnectorType.));
  //outputs.add(new Connector("",ConnectorType.));
  connectionSize = 20;
  midDistance = 70;
  Connectionpadding = 15;
  ConnectionOffset = 30;
  conectorDistance = 13;
  spacing = 70;
  nameSize = 50;
  componentNameSize = 20;
  Namepadding = 30;
}

void setup() {
  size(1000, 800);
  inputs = new ArrayList<>();
  outputs = new ArrayList<>();
  loadImages();
  init();
  noLoop();
}

void draw() {
  background(51);


  int block_Width = determinWidth();
  int block_Height = determinHeight();
  int carrySize = 0;
  if (leftCarry || rightCarry) {
    carrySize = Carry_Left.height;
  }
  block = createGraphics(block_Width+Top_Right.width*2, block_Height+carrySize+Top_Left.height+Bottom_Left.height);
  block.beginDraw();
  block.background(0, 0, 0, 0);

  block.noStroke();
  block.fill(type);
  block.rect(ofx+9, ofy+9, Top_Left.width+Top_Right.width+block_Width-18, 100);
  block.fill(51);
  block.rect(ofx+9, ofy+Top_Left.height-20, Top_Left.width+Top_Right.width+block_Width-18, block_Height+Bottom_Left.height+13+carrySize);
  block.image(Top_Left, ofx, ofy);
  block.image(Top_Right, ofx+block_Width+Top_Right.width, ofy);
  Top_Mid.resize(block_Width, Top_Mid.height);
  block.image(Top_Mid, ofx+Top_Left.width, ofy);
  block.fill(#D3D3D3);
  block.textSize(nameSize);
  block.textAlign(LEFT, CENTER);
  block.text(Name, ofx+Top_Left.width+Namepadding, ofy+91/2);
  if (type == BlockType.Component) {
    block.textSize(componentNameSize);
    block.textAlign(CENTER, CENTER);
    block.text(ComponentName, ofx+block.width/2, ofy+91/2+40);
  }
  if (leftCarry || rightCarry) {
    if (leftCarry) {
      block.image(Carry_Left, ofx, ofy+Top_Left.height);
    } else {
      block.image(Carry_Left_None, ofx, ofy+Top_Left.height);
    }
    if (rightCarry) {
      block.image(Carry_Right, ofx+block_Width+Top_Right.width-10, ofy+Top_Left.height);
    } else {
      block.image(Carry_Right_None, ofx+block_Width+Top_Right.width-10, ofy+Top_Left.height);
    }
  }

  block.image(Bottom_Left, ofx, ofy+Top_Left.height+block_Height+carrySize);
  block.image(Bottom_Right, ofx+block_Width+Top_Right.width, ofy+Top_Left.height+block_Height+carrySize);
  Mid.resize(Mid.width, block_Height);
  block.image(Mid, ofx, ofy+Top_Left.height+carrySize);
  block.image(Mid, ofx+block_Width+Top_Right.width+17, ofy+Top_Left.height+carrySize);
  Bottom_Mid.resize(block_Width, 10);
  block.image(Bottom_Mid, ofx+Bottom_Left.width, ofy+Top_Left.height+block_Height+17+carrySize);
  block.ellipseMode(RADIUS);
  block.textSize(connectionSize);
  block.textAlign(LEFT, CENTER);
  int di = (block_Height+ConnectionOffset*2)/(inputs.size()+1);
  for (int i = 0; i < inputs.size(); i++) {
    if (inputs.get(i).c == ConnectorType.Carry) {
      block.fill(#D3D3D3);
      block.text(inputs.get(i).name, ofx+Top_Left.width+Connectionpadding, ofy+Top_Left.height+di*(i+1)-ConnectionOffset+carrySize);
      block.image(Carry_Right, ofx+block_Width+Top_Right.width-10, ofy+Top_Left.height+di*(i+1)-ConnectionOffset+carrySize-10);
    } else {
      block.fill(#D3D3D3);
      block.text(inputs.get(i).name, ofx+Top_Left.width+Connectionpadding, ofy+Top_Left.height+di*(i+1)-ConnectionOffset+carrySize);
      block.fill(inputs.get(i).c);
      block.ellipse(ofx+Top_Left.width+Connectionpadding-conectorDistance, ofy+Top_Left.height+di*(i+1)-ConnectionOffset+5+carrySize, 5, 5);
    }
  }
  block.textAlign(RIGHT, CENTER);
  int du = (block_Height+ConnectionOffset*2)/(outputs.size()+1);
  for (int i = 0; i < outputs.size(); i++) {
    if (outputs.get(i).c == ConnectorType.Carry) {
      block.fill(#D3D3D3);
      block.text(outputs.get(i).name, ofx+Top_Left.width+block_Width-Connectionpadding, ofy+Top_Left.height+du*(i+1)-ConnectionOffset+carrySize);
      block.image(Carry_Right_Mid, ofx+block_Width+Top_Right.width-10, ofy+Top_Left.height+du*(i+1)-ConnectionOffset+carrySize-10);
    } else {
      block.fill(#D3D3D3);
      block.text(outputs.get(i).name, ofx+Top_Left.width+block_Width-Connectionpadding, ofy+Top_Left.height+du*(i+1)-ConnectionOffset+carrySize);
      block.fill(outputs.get(i).c);
      block.ellipse(ofx+Top_Left.width+block_Width-Connectionpadding+conectorDistance, ofy+Top_Left.height+du*(i+1)-ConnectionOffset+5+carrySize, 5, 5);
    }
  }
  block.endDraw();
  image(block, 100, 100);
  block.save("Saves/"+Name+".png");
}

int determinHeight() {
  int i = max(inputs.size(), outputs.size());
  return max(i*spacing - 2*ConnectionOffset, 1);
}


int determinWidth() {
  return max(getNameWidth(), getConnectionWidth());
}
int getNameWidth() {
  textSize(nameSize);
  return (int) textWidth(Name) + 2*Namepadding;
}

int getConnectionWidth() {
  textSize(connectionSize);
  int maxWi = 0;
  for (Connector s : inputs) {
    int w = (int) textWidth(s.name);
    if (w > maxWi) {
      maxWi = w;
    }
  }
  int maxWo = 0;
  for (Connector s : outputs) {
    int w = (int) textWidth(s.name);
    if (w > maxWo) {
      maxWo = w;
    }
  }

  return midDistance + 2*Connectionpadding+maxWo+maxWi;
}


void loadImages() {
  Top_Left = loadImage("Outline/Top_Left.png");
  Top_Right = loadImage("Outline/Top_Right.png");
  Top_Mid = loadImage("Outline/Top_Mid.png");
  Bottom_Left = loadImage("Outline/Bottom_Left.png");
  Bottom_Right = loadImage("Outline/Bottom_Right.png");
  Mid = loadImage("Outline/Bottom_Mid.png");
  Bottom_Mid = loadImage("Outline/Bottom_Mid.png");
  Carry_Left = loadImage("Outline/Carry_Left.png");
  Carry_Right = loadImage("Outline/Carry_Right.png");
  Carry_Left_Mid = loadImage("Outline/Carry_Left_Mid.png");
  Carry_Right_Mid = loadImage("Outline/Carry_Right_Mid.png");
  Carry_Left_None = loadImage("Outline/Carry_Left_None.png");
  Carry_Right_None = loadImage("Outline/Carry_Right_None.png");
}
