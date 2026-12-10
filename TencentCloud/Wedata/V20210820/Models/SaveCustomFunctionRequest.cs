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

    public class SaveCustomFunctionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Function Unique Identifier
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FunctionId")]
        public string FunctionId{ get; set; }

        /// <summary>
        /// Classification: Window functions, Aggregation functions, Date functions...
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Kind")]
        public string Kind{ get; set; }

        /// <summary>
        /// Cluster Engine Instance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterIdentifier")]
        public string ClusterIdentifier{ get; set; }

        /// <summary>
        /// Class
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassName")]
        public string ClassName{ get; set; }

        /// <summary>
        /// Resource list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceList")]
        public FunctionResource[] ResourceList{ get; set; }

        /// <summary>
        /// Function Description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Usage
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Usage")]
        public string Usage{ get; set; }

        /// <summary>
        /// Parameter description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParamDesc")]
        public string ParamDesc{ get; set; }

        /// <summary>
        /// Return value description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReturnDesc")]
        public string ReturnDesc{ get; set; }

        /// <summary>
        /// Sample code
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Example")]
        public string Example{ get; set; }

        /// <summary>
        /// Project ID, cannot be modified, used by DLC when saving the function
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// Database Name, cannot be modified, used by DLC when saving the function
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbName")]
        public string DbName{ get; set; }

        /// <summary>
        /// Function Name, cannot be modified, used by DLC when saving the function
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FunctionId", this.FunctionId);
            this.SetParamSimple(map, prefix + "Kind", this.Kind);
            this.SetParamSimple(map, prefix + "ClusterIdentifier", this.ClusterIdentifier);
            this.SetParamSimple(map, prefix + "ClassName", this.ClassName);
            this.SetParamArrayObj(map, prefix + "ResourceList.", this.ResourceList);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Usage", this.Usage);
            this.SetParamSimple(map, prefix + "ParamDesc", this.ParamDesc);
            this.SetParamSimple(map, prefix + "ReturnDesc", this.ReturnDesc);
            this.SetParamSimple(map, prefix + "Example", this.Example);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "DbName", this.DbName);
            this.SetParamSimple(map, prefix + "Name", this.Name);
        }
    }
}

