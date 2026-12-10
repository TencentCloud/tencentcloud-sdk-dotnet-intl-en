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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class FileTamperRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Process path
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessPath")]
        public string ProcessPath{ get; set; }

        /// <summary>
        /// Accessed file path
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Target")]
        public string Target{ get; set; }

        /// <summary>
        /// Recommended action: skip: skip; alarm: alert
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }

        /// <summary>
        /// Monitoring behavior
        /// <li>read: read file</li>
        /// <li>write: modify file</li>
        /// <li>read-write: read and modify file</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileAction")]
        public string FileAction{ get; set; }

        /// <summary>
        /// Command line parameter not filled
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Args")]
        public string Args{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProcessPath", this.ProcessPath);
            this.SetParamSimple(map, prefix + "Target", this.Target);
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "FileAction", this.FileAction);
            this.SetParamSimple(map, prefix + "Args", this.Args);
        }
    }
}

