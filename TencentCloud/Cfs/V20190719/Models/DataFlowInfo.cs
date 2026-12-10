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

    public class DataFlowInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Data flow management ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataFlowId")]
        public string DataFlowId{ get; set; }

        /// <summary>
        /// <p>Data flow name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataFlowName")]
        public string DataFlowName{ get; set; }

        /// <summary>
        /// <p>Source data type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceStorageType")]
        public string SourceStorageType{ get; set; }

        /// <summary>
        /// <p>Source storage address</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceStorageAddress")]
        public string SourceStorageAddress{ get; set; }

        /// <summary>
        /// <p>Source path</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourcePath")]
        public string SourcePath{ get; set; }

        /// <summary>
        /// <p>Target path in the file system specified when setting data flow. It must start with /cfs/ and represents a logical path inside the file storage instance, not a local mount point path.<br>Example:</p><ul><li>If the CFS root directory / is mounted, and you need to map the source directory on object storage to test1/test2 under the mount path, the value of this parameter is /cfs/test1/test2.</li><li>If the CFS subdirectory /subdir is mounted, and you need to map the source directory on object storage to test1/test2 under the mount path, the value of this parameter is /cfs/subdir/test1/test2.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetPath")]
        public string TargetPath{ get; set; }

        /// <summary>
        /// <p>available: effective<br>pending: configuring<br>unavailable: ineffective<br>deleting: deleting</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreationTime")]
        public string CreationTime{ get; set; }

        /// <summary>
        /// <p>File system ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemId")]
        public string FileSystemId{ get; set; }

        /// <summary>
        /// <p>0: Disable automatic update.</p><p>1: Enable automatic update.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRefresh")]
        public ulong? AutoRefresh{ get; set; }

        /// <summary>
        /// <p>Topic parameter used by KafkaConsumer for consumption</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserKafkaTopic")]
        public string UserKafkaTopic{ get; set; }

        /// <summary>
        /// <p>Service address</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerAddr")]
        public string ServerAddr{ get; set; }

        /// <summary>
        /// <p>Kafka consumer username</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// <p>Status of automatic refresh. available: effective<br>pending: configuring<br>unavailable: ineffective</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRefreshStatus")]
        public string AutoRefreshStatus{ get; set; }

        /// <summary>
        /// <p>Time when automatic refresh is enabled</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRefreshTime")]
        public string AutoRefreshTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DataFlowId", this.DataFlowId);
            this.SetParamSimple(map, prefix + "DataFlowName", this.DataFlowName);
            this.SetParamSimple(map, prefix + "SourceStorageType", this.SourceStorageType);
            this.SetParamSimple(map, prefix + "SourceStorageAddress", this.SourceStorageAddress);
            this.SetParamSimple(map, prefix + "SourcePath", this.SourcePath);
            this.SetParamSimple(map, prefix + "TargetPath", this.TargetPath);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreationTime", this.CreationTime);
            this.SetParamSimple(map, prefix + "FileSystemId", this.FileSystemId);
            this.SetParamSimple(map, prefix + "AutoRefresh", this.AutoRefresh);
            this.SetParamSimple(map, prefix + "UserKafkaTopic", this.UserKafkaTopic);
            this.SetParamSimple(map, prefix + "ServerAddr", this.ServerAddr);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "AutoRefreshStatus", this.AutoRefreshStatus);
            this.SetParamSimple(map, prefix + "AutoRefreshTime", this.AutoRefreshTime);
        }
    }
}

