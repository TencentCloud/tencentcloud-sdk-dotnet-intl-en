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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class SnapshotOperateLog : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Operation type
        /// CreateCfsSnapshot: Creates a snapshot
        /// DeleteCfsSnapshot: Deletes a snapshot
        /// CreateCfsFileSystem: Creates a file system
        /// UpdateCfsSnapshotAttribute: Updates a snapshot
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }

        /// <summary>
        /// Operation time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionTime")]
        public string ActionTime{ get; set; }

        /// <summary>
        /// Operation name
        /// CreateCfsSnapshot
        /// DeleteCfsSnapshot
        /// CreateCfsFileSystem
        /// UpdateCfsSnapshotAttribute
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionName")]
        public string ActionName{ get; set; }

        /// <summary>
        /// Operator uin.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public string Operator{ get; set; }

        /// <summary>
        /// 1-In progress; 2-Succeeded; 3-Failed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Result")]
        public ulong? Result{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "ActionTime", this.ActionTime);
            this.SetParamSimple(map, prefix + "ActionName", this.ActionName);
            this.SetParamSimple(map, prefix + "Operator", this.Operator);
            this.SetParamSimple(map, prefix + "Result", this.Result);
        }
    }
}

