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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class LogSearchResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Time")]
        public long? Time{ get; set; }

        /// <summary>
        /// <p>Topic.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }

        /// <summary>
        /// <p>Topic name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicName")]
        public string TopicName{ get; set; }

        /// <summary>
        /// <p>Source.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// <p>File name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// <p>pkgid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PkgId")]
        public string PkgId{ get; set; }

        /// <summary>
        /// <p>pkglogid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PkgLogId")]
        public string PkgLogId{ get; set; }

        /// <summary>
        /// <p>json data.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogJson")]
        public string LogJson{ get; set; }

        /// <summary>
        /// <p>host name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostName")]
        public string HostName{ get; set; }

        /// <summary>
        /// <p>log information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RawLog")]
        public string RawLog{ get; set; }

        /// <summary>
        /// <p>Index status.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexStatus")]
        public string IndexStatus{ get; set; }

        /// <summary>
        /// <p>Highlighted information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighLights")]
        public LogHighLightItem[] HighLights{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Time", this.Time);
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
            this.SetParamSimple(map, prefix + "TopicName", this.TopicName);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "PkgId", this.PkgId);
            this.SetParamSimple(map, prefix + "PkgLogId", this.PkgLogId);
            this.SetParamSimple(map, prefix + "LogJson", this.LogJson);
            this.SetParamSimple(map, prefix + "HostName", this.HostName);
            this.SetParamSimple(map, prefix + "RawLog", this.RawLog);
            this.SetParamSimple(map, prefix + "IndexStatus", this.IndexStatus);
            this.SetParamArrayObj(map, prefix + "HighLights.", this.HighLights);
        }
    }
}

