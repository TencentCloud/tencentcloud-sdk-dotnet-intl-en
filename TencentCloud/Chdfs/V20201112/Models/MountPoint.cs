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

    public class MountPoint : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Mount point ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountPointId")]
        public string MountPointId{ get; set; }

        /// <summary>
        /// Mount point name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountPointName")]
        public string MountPointName{ get; set; }

        /// <summary>
        /// File system ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemId")]
        public string FileSystemId{ get; set; }

        /// <summary>
        /// Mount point status (1: enabled; 2: disabled)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// Creation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// List of IDs of the bound permission groups
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessGroupIds")]
        public string[] AccessGroupIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MountPointId", this.MountPointId);
            this.SetParamSimple(map, prefix + "MountPointName", this.MountPointName);
            this.SetParamSimple(map, prefix + "FileSystemId", this.FileSystemId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamArraySimple(map, prefix + "AccessGroupIds.", this.AccessGroupIds);
        }
    }
}

