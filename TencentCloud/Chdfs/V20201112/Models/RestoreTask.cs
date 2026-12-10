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

namespace TencentCloud.Chdfs.V20201112.Models
{
    using System.Collections.Generic;

    public class RestoreTask : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Restoration task ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestoreTaskId")]
        public ulong? RestoreTaskId{ get; set; }

        /// <summary>
        /// Restoration task file path
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilePath")]
        public string FilePath{ get; set; }

        /// <summary>
        /// Restoration task type (`1`: standard; `2`: expedited; `3`: bulk, with only the expedited type available currently)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public ulong? Type{ get; set; }

        /// <summary>
        /// Validity period (in days) of the temporary copy generated during restoration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Days")]
        public ulong? Days{ get; set; }

        /// <summary>
        /// Restoration task status (1: binding file; 2: file binding completed; 3: restoring file; 4: file restoration completed)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// Creation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RestoreTaskId", this.RestoreTaskId);
            this.SetParamSimple(map, prefix + "FilePath", this.FilePath);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Days", this.Days);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
        }
    }
}

