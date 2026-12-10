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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class LogContextInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Log source device
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// Collection path
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filename")]
        public string Filename{ get; set; }

        /// <summary>
        /// Log content
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// Log package number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PkgId")]
        public string PkgId{ get; set; }

        /// <summary>
        /// Log number in log package
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PkgLogId")]
        public long? PkgLogId{ get; set; }

        /// <summary>
        /// Log timestamp
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BTime")]
        public long? BTime{ get; set; }

        /// <summary>
        /// Log source host name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostName")]
        public string HostName{ get; set; }

        /// <summary>
        /// Raw log (only available when there is an error in creating the log index).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RawLog")]
        public string RawLog{ get; set; }

        /// <summary>
        /// Cause for log index creation exception. It has a value only when a log index creation exception occurs.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexStatus")]
        public string IndexStatus{ get; set; }

        /// <summary>
        /// Highlighted description of the log content
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighLights")]
        public HighLightItem[] HighLights{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "Filename", this.Filename);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "PkgId", this.PkgId);
            this.SetParamSimple(map, prefix + "PkgLogId", this.PkgLogId);
            this.SetParamSimple(map, prefix + "BTime", this.BTime);
            this.SetParamSimple(map, prefix + "HostName", this.HostName);
            this.SetParamSimple(map, prefix + "RawLog", this.RawLog);
            this.SetParamSimple(map, prefix + "IndexStatus", this.IndexStatus);
            this.SetParamArrayObj(map, prefix + "HighLights.", this.HighLights);
        }
    }
}

