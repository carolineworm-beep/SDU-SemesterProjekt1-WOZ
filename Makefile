TARGETS = \
	woz.zip \

all: ${TARGETS}

clean:
	touch dummy~
	rm        *~

mrproper: clean
	touch  bin obj
	rm -Rf bin obj

.PHONY: woz.zip
woz.zip: 
	git archive --format=zip -o woz.zip HEAD

startup:
	dotnet build

startup-sim:
	dotnet run

