"""Offline feasibility experiment for issue 29. No network or deployment."""
import json
import re
import unittest

def convert(raw, name, version):
    obj = json.loads(raw)
    if not isinstance(obj, dict) or obj.get('schemaVersion') != '1':
        raise ValueError('unknown schema')
    if (obj.get('serviceName'), obj.get('version')) != (name, version):
        raise ValueError('unexpected recipe')
    config = obj.get('config')
    if not isinstance(config, dict) or set(config) != {'image'}:
        raise ValueError('only an image is supported in this experiment')
    image = config['image']
    if not isinstance(image, str) or not re.fullmatch(r'[a-z0-9-]+:[A-Za-z0-9_.-]+', image):
        raise ValueError('invalid image')
    return {'services': [{'name': name, 'image': image}]}

sample = dict(serviceName='redis', version='7', schemaVersion='1', config={'image':'redis:7'})

class Contract(unittest.TestCase):
    def test_round_trip(self):
        self.assertEqual(convert(json.dumps(sample), 'redis', '7'),
                         {'services':[{'name':'redis','image':'redis:7'}]})

    def test_rejections(self):
        for change in [dict(version='8'),dict(serviceName='other'),dict(schemaVersion='2'),
                       dict(config={}),dict(config='{}'),dict(config={'image':'redis:7','command':'x'}),
                       dict(config={'image':'bad image'})]:
            with self.subTest(change=change), self.assertRaises(ValueError):
                convert(json.dumps({**sample, **change}), 'redis','7')

if __name__ == '__main__':
    unittest.main()
