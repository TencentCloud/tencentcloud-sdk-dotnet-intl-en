/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class LogFormat : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Log output format. Valid values:</p><ul><li>json: Use the preset log output format JSON Lines, where fields in a single log are presented as key-value pairs.</li><li>csv: Use the preset log output format csv, where only field values are presented in a single log, without field names.</li><li>template: Use a custom output template, which supports custom layout and concatenation in a single log according to the custom template. This must be used together with the RecordTemplate field.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FormatType")]
        public string FormatType{ get; set; }

        /// <summary>
        /// <p>String added before each log shipping batch. Each log shipping batch may contain multiple log records.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchPrefix")]
        public string BatchPrefix{ get; set; }

        /// <summary>
        /// <p>String appended after each log shipping batch.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchSuffix")]
        public string BatchSuffix{ get; set; }

        /// <summary>
        /// <p>Log prefix, a string added before each log record.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordPrefix")]
        public string RecordPrefix{ get; set; }

        /// <summary>
        /// <p>Log suffix, a string appended after each log record.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordSuffix")]
        public string RecordSuffix{ get; set; }

        /// <summary>
        /// <p>Log delimiter, a string inserted between log records as a separator. Valid values:</p><ul><li>\n: Line break</li><li>\t: Tab</li><li>,: Halfwidth comma</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordDelimiter")]
        public string RecordDelimiter{ get; set; }

        /// <summary>
        /// <p>Log template, the output template for a single log, with a length limit of 4 KB. It takes effect only when FormatType = template. It supports custom layout and concatenation of configured push fields according to the template.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordTemplate")]
        public string RecordTemplate{ get; set; }

        /// <summary>
        /// <p>Field delimiter, a string inserted between fields within a single log record as a separator. It takes effect only when FormatType = csv. Valid values:<ul><li>\t: Tab</li><li>,: Halfwidth comma</li><li>;: Halfwidth semicolon</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldDelimiter")]
        public string FieldDelimiter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FormatType", this.FormatType);
            this.SetParamSimple(map, prefix + "BatchPrefix", this.BatchPrefix);
            this.SetParamSimple(map, prefix + "BatchSuffix", this.BatchSuffix);
            this.SetParamSimple(map, prefix + "RecordPrefix", this.RecordPrefix);
            this.SetParamSimple(map, prefix + "RecordSuffix", this.RecordSuffix);
            this.SetParamSimple(map, prefix + "RecordDelimiter", this.RecordDelimiter);
            this.SetParamSimple(map, prefix + "RecordTemplate", this.RecordTemplate);
            this.SetParamSimple(map, prefix + "FieldDelimiter", this.FieldDelimiter);
        }
    }
}

