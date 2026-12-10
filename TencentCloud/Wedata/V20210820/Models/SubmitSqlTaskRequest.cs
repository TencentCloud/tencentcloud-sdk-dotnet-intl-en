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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class SubmitSqlTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Database Type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseType")]
        public string DatabaseType{ get; set; }

        /// <summary>
        /// Data Source ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceId")]
        public long? DatasourceId{ get; set; }

        /// <summary>
        /// Resource Group ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// Script File ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScriptId")]
        public string ScriptId{ get; set; }

        /// <summary>
        /// Project ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// Database name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseName")]
        public string DatabaseName{ get; set; }

        /// <summary>
        /// Execution Engine Instance ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineId")]
        public string EngineId{ get; set; }

        /// <summary>
        /// Script Content
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScriptContent")]
        public string ScriptContent{ get; set; }

        /// <summary>
        /// Resource Queue
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceQueue")]
        public string ResourceQueue{ get; set; }

        /// <summary>
        /// Database Type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceType")]
        public string DatasourceType{ get; set; }

        /// <summary>
        /// Compute Resource Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputeResource")]
        public string ComputeResource{ get; set; }

        /// <summary>
        /// Advanced Running Parameters
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunParams")]
        public string RunParams{ get; set; }

        /// <summary>
        /// Advanced Settings
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfParams")]
        public string ConfParams{ get; set; }

        /// <summary>
        /// Whether the script content is Base64 encrypted
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScriptEncryption")]
        public bool? ScriptEncryption{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DatabaseType", this.DatabaseType);
            this.SetParamSimple(map, prefix + "DatasourceId", this.DatasourceId);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "ScriptId", this.ScriptId);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "DatabaseName", this.DatabaseName);
            this.SetParamSimple(map, prefix + "EngineId", this.EngineId);
            this.SetParamSimple(map, prefix + "ScriptContent", this.ScriptContent);
            this.SetParamSimple(map, prefix + "ResourceQueue", this.ResourceQueue);
            this.SetParamSimple(map, prefix + "DatasourceType", this.DatasourceType);
            this.SetParamSimple(map, prefix + "ComputeResource", this.ComputeResource);
            this.SetParamSimple(map, prefix + "RunParams", this.RunParams);
            this.SetParamSimple(map, prefix + "ConfParams", this.ConfParams);
            this.SetParamSimple(map, prefix + "ScriptEncryption", this.ScriptEncryption);
        }
    }
}

