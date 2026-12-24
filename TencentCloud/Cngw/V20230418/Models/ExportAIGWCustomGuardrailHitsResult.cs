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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class ExportAIGWCustomGuardrailHitsResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Actual export format.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Format")]
        public string Format{ get; set; }

        /// <summary>
        /// <p>Number of moderation records actually encoded into the exported content, up to 1000.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RowCount")]
        public long? RowCount{ get; set; }

        /// <summary>
        /// <p>Whether the export truncation condition of up to 1000 records per export is reached. If true, more records may exist. Narrow the time range and export them separately.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Truncated")]
        public bool? Truncated{ get; set; }

        /// <summary>
        /// <p>Base64-encoded string of the CSV/JSON file content. Decode it with Base64 before saving. It is not a download URL.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Format", this.Format);
            this.SetParamSimple(map, prefix + "RowCount", this.RowCount);
            this.SetParamSimple(map, prefix + "Truncated", this.Truncated);
            this.SetParamSimple(map, prefix + "Content", this.Content);
        }
    }
}

